CREATE TABLE [admin].[DashboardChartConfiguration] (
    [Id]                   INT IDENTITY (1, 1) NOT NULL,
    [DashboardProfileId]   INT NOT NULL,
    [ChartConfigurationId] INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DashboardChartConfiguration_ChartConfiguration] FOREIGN KEY ([ChartConfigurationId]) REFERENCES [admin].[ChartConfiguration] ([Id]),
    CONSTRAINT [FK_DashboardChartConfiguration_DashboardProfile] FOREIGN KEY ([DashboardProfileId]) REFERENCES [admin].[DashboardProfile] ([Id]) ON DELETE CASCADE
);

