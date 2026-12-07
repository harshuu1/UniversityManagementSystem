CREATE TABLE [admin].[DashboardLink] (
    [Id]                 INT IDENTITY (1, 1) NOT NULL,
    [DashboardProfileId] INT NOT NULL,
    [LinkId]             INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DashboardLink_DashboardProfile] FOREIGN KEY ([DashboardProfileId]) REFERENCES [admin].[DashboardProfile] ([Id])
);

