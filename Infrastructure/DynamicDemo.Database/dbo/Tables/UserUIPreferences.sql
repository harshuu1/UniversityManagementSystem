CREATE TABLE [dbo].[UserUIPreferences] (
    [UserId]             INT            NOT NULL,
    [ThemeClarity]       INT            CONSTRAINT [DF_UserUIPreferences_ThemeClarity] DEFAULT ((80)) NOT NULL,
    [ThemeFont]          NVARCHAR (50)  CONSTRAINT [DF_UserUIPreferences_ThemeFont] DEFAULT (N'inter') NOT NULL,
    [UpdatedDate]        DATETIME2 (7)  CONSTRAINT [DF_UserUIPreferences_UpdatedDate] DEFAULT (getutcdate()) NOT NULL,
    [ThemeName]          NVARCHAR (100) CONSTRAINT [DF_UserUIPreferences_ThemeName] DEFAULT (N'default') NOT NULL,
    [ThemePreset]        NVARCHAR (50)  CONSTRAINT [DF_UserUIPreferences_ThemePreset] DEFAULT (N'balanced') NOT NULL,
    [FontSize]           NVARCHAR (20)  CONSTRAINT [DF_UserUIPreferences_FontSize] DEFAULT (N'14px') NOT NULL,
    [BorderRadius]       NVARCHAR (20)  CONSTRAINT [DF_UserUIPreferences_BorderRadius] DEFAULT (N'16px') NOT NULL,
    [TextPrimary]        NVARCHAR (30)  NULL,
    [TextSecondary]      NVARCHAR (30)  NULL,
    [SidebarText]        NVARCHAR (30)  NULL,
    [AccentColor]        NVARCHAR (30)  NULL,
    [AuraTheme]          NVARCHAR (50)  CONSTRAINT [DF_UserUIPreferences_AuraTheme] DEFAULT (N'ocean') NOT NULL,
    [HasCustomOverrides] BIT            CONSTRAINT [DF_UserUIPreferences_HasCustomOverrides] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_UserUIPreferences] PRIMARY KEY CLUSTERED ([UserId] ASC)
);
