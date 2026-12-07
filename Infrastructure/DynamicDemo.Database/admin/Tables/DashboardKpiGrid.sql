CREATE TABLE [admin].[DashboardKpiGrid] (
    [Id]                 INT IDENTITY (1, 1) NOT NULL,
    [DashboardProfileId] INT NOT NULL,
    [KpiId]              INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DashboardKpiGrid_DashboardProfile] FOREIGN KEY ([DashboardProfileId]) REFERENCES [admin].[DashboardProfile] ([Id]),
    CONSTRAINT [FK_DashboardKpiGrid_Kpi] FOREIGN KEY ([KpiId]) REFERENCES [admin].[Kpi] ([Id])
);

