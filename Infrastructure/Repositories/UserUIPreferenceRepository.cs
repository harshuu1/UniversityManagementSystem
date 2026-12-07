using System.Collections.Concurrent;
using Dapper;
using Entities.Models.UI;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class UserUIPreferenceRepository(DbContext context) : IUserUIPreference
    {
        private readonly DbContext _context = context;
        private static readonly ConcurrentDictionary<string, bool> _verifiedDatabases = new(StringComparer.OrdinalIgnoreCase);

        private async Task EnsureSchemaAsync(System.Data.IDbConnection connection)
        {
            var dbKey = connection.Database ?? "default";
            if (_verifiedDatabases.ContainsKey(dbKey))
                return;

            const string ensureSql = @"
IF OBJECT_ID('dbo.UserUIPreferences', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserUIPreferences] (
        [UserId] INT NOT NULL PRIMARY KEY,
        [ThemeClarity] INT NOT NULL CONSTRAINT [DF_UserUIPreferences_ThemeClarity] DEFAULT ((80)),
        [ThemeFont] NVARCHAR(50) NOT NULL CONSTRAINT [DF_UserUIPreferences_ThemeFont] DEFAULT (N'inter'),
        [UpdatedDate] DATETIME2 NOT NULL CONSTRAINT [DF_UserUIPreferences_UpdatedDate] DEFAULT (GETUTCDATE())
    );
END
IF COL_LENGTH('dbo.UserUIPreferences', 'ThemeName') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [ThemeName] NVARCHAR(100) NOT NULL CONSTRAINT [DF_UserUIPreferences_ThemeName] DEFAULT (N'default');
IF COL_LENGTH('dbo.UserUIPreferences', 'ThemePreset') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [ThemePreset] NVARCHAR(50) NOT NULL CONSTRAINT [DF_UserUIPreferences_ThemePreset] DEFAULT (N'balanced');
IF COL_LENGTH('dbo.UserUIPreferences', 'FontSize') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [FontSize] NVARCHAR(20) NOT NULL CONSTRAINT [DF_UserUIPreferences_FontSize] DEFAULT (N'14px');
IF COL_LENGTH('dbo.UserUIPreferences', 'BorderRadius') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [BorderRadius] NVARCHAR(20) NOT NULL CONSTRAINT [DF_UserUIPreferences_BorderRadius] DEFAULT (N'16px');
IF COL_LENGTH('dbo.UserUIPreferences', 'TextPrimary') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [TextPrimary] NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.UserUIPreferences', 'TextSecondary') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [TextSecondary] NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.UserUIPreferences', 'SidebarText') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [SidebarText] NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.UserUIPreferences', 'AccentColor') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [AccentColor] NVARCHAR(30) NULL;
IF COL_LENGTH('dbo.UserUIPreferences', 'AuraTheme') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [AuraTheme] NVARCHAR(50) NOT NULL CONSTRAINT [DF_UserUIPreferences_AuraTheme] DEFAULT (N'ocean');
IF COL_LENGTH('dbo.UserUIPreferences', 'HasCustomOverrides') IS NULL
    ALTER TABLE [dbo].[UserUIPreferences] ADD [HasCustomOverrides] BIT NOT NULL CONSTRAINT [DF_UserUIPreferences_HasCustomOverrides] DEFAULT ((0));";

            await connection.ExecuteAsync(ensureSql);
            _verifiedDatabases[dbKey] = true;
        }

        public async Task<UserUIPreferenceModel> GetByUserIdAsync(int userId)
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaAsync(connection);

            const string sql = @"
SELECT
    UserId,
    ThemeName,
    ThemeClarity,
    ThemePreset,
    ThemeFont,
    FontSize,
    BorderRadius,
    TextPrimary,
    TextSecondary,
    SidebarText,
    AccentColor,
    AuraTheme,
    HasCustomOverrides,
    UpdatedDate
FROM [dbo].[UserUIPreferences]
WHERE UserId = @UserId;";

            var existing = await connection.QueryFirstOrDefaultAsync<UserUIPreferenceModel>(sql, new { UserId = userId });
            return existing ?? new UserUIPreferenceModel { UserId = userId };
        }

        public async Task<UserUIPreferenceModel> UpsertAsync(int userId, UserUIPreferenceModel model)
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaAsync(connection);

            var clean = new UserUIPreferenceModel
            {
                UserId = userId,
                ThemeName = TrimOrDefault(model.ThemeName, "default", 100),
                ThemeClarity = Math.Clamp(model.ThemeClarity <= 0 ? 80 : model.ThemeClarity, 20, 100),
                ThemePreset = TrimOrDefault(model.ThemePreset, "balanced", 50),
                ThemeFont = TrimOrDefault(model.ThemeFont, "inter", 50),
                FontSize = TrimOrDefault(model.FontSize, "14px", 20),
                BorderRadius = TrimOrDefault(model.BorderRadius, "16px", 20),
                TextPrimary = TrimOrNull(model.TextPrimary, 30),
                TextSecondary = TrimOrNull(model.TextSecondary, 30),
                SidebarText = TrimOrNull(model.SidebarText, 30),
                AccentColor = TrimOrNull(model.AccentColor, 30),
                AuraTheme = TrimOrDefault(model.AuraTheme, "ocean", 50),
                HasCustomOverrides = model.HasCustomOverrides
            };

            const string mergeSql = @"
MERGE [dbo].[UserUIPreferences] AS target
USING (SELECT @UserId AS UserId) AS source
ON target.UserId = source.UserId
WHEN MATCHED THEN
    UPDATE SET
        ThemeName = @ThemeName,
        ThemeClarity = @ThemeClarity,
        ThemePreset = @ThemePreset,
        ThemeFont = @ThemeFont,
        FontSize = @FontSize,
        BorderRadius = @BorderRadius,
        TextPrimary = @TextPrimary,
        TextSecondary = @TextSecondary,
        SidebarText = @SidebarText,
        AccentColor = @AccentColor,
        AuraTheme = @AuraTheme,
        HasCustomOverrides = @HasCustomOverrides,
        UpdatedDate = GETUTCDATE()
WHEN NOT MATCHED THEN
    INSERT (UserId, ThemeName, ThemeClarity, ThemePreset, ThemeFont, FontSize, BorderRadius, TextPrimary, TextSecondary, SidebarText, AccentColor, AuraTheme, HasCustomOverrides, UpdatedDate)
    VALUES (@UserId, @ThemeName, @ThemeClarity, @ThemePreset, @ThemeFont, @FontSize, @BorderRadius, @TextPrimary, @TextSecondary, @SidebarText, @AccentColor, @AuraTheme, @HasCustomOverrides, GETUTCDATE());

SELECT
    UserId,
    ThemeName,
    ThemeClarity,
    ThemePreset,
    ThemeFont,
    FontSize,
    BorderRadius,
    TextPrimary,
    TextSecondary,
    SidebarText,
    AccentColor,
    AuraTheme,
    HasCustomOverrides,
    UpdatedDate
FROM [dbo].[UserUIPreferences]
WHERE UserId = @UserId;";

            var saved = await connection.QueryFirstAsync<UserUIPreferenceModel>(mergeSql, clean);
            return saved;
        }

        private static string TrimOrDefault(string? value, string fallback, int maxLen)
        {
            if (string.IsNullOrWhiteSpace(value)) return fallback;
            var trimmed = value.Trim();
            return trimmed.Length > maxLen ? trimmed[..maxLen] : trimmed;
        }

        private static string? TrimOrNull(string? value, int maxLen)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var trimmed = value.Trim();
            return trimmed.Length > maxLen ? trimmed[..maxLen] : trimmed;
        }
    }
}
