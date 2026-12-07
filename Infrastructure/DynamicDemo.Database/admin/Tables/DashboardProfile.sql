CREATE TABLE [admin].[DashboardProfile] (
    [Id]                 INT            IDENTITY (1, 1) NOT NULL,
    [Name]               NVARCHAR (100) NOT NULL,
    [Description]        NVARCHAR (255) NULL,
    [IsKpiGrid]          BIT            DEFAULT ((0)) NULL,
    [IsNotificationGrid] BIT            DEFAULT ((0)) NULL,
    [CreatedDate]        DATETIME       CONSTRAINT [DF_DashboardProfile_CreatedDate] DEFAULT (getutcdate()) NULL,
    [CreatedBy]          INT            NULL,
    [ModifiedBy]         INT            NULL,
    [ModifiedDate]       DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

