CREATE TABLE [admin].[DashboardNotificationGrid] (
    [Id]                 INT IDENTITY (1, 1) NOT NULL,
    [DashboardProfileId] INT NOT NULL,
    [NotificationId]     INT NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_DashboardNotificationGrid_DashboardProfile] FOREIGN KEY ([DashboardProfileId]) REFERENCES [admin].[DashboardProfile] ([Id]),
    CONSTRAINT [FK_DashboardNotificationGrid_Notification] FOREIGN KEY ([NotificationId]) REFERENCES [admin].[Notification] ([Id])
);

