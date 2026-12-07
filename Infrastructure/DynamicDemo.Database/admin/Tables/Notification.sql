CREATE TABLE [admin].[Notification] (
    [Id]                INT            IDENTITY (1, 1) NOT NULL,
    [Notification]      VARCHAR (1000) NULL,
    [StartDate]         DATETIME       NULL,
    [CreatedBy]         INT            NULL,
    [CreatedDate]       DATETIME       CONSTRAINT [DF_dbo_Notification_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]        INT            NULL,
    [ModifiedDate]      DATETIME       NULL,
    [NotificationTitle] VARCHAR (1000) NULL,
    [PredefinedQueryId] INT            NULL,
    [RecurrenceRule]    NVARCHAR (MAX) NULL,
    [FormId]            INT            NULL,
    [ReportId]          INT            NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [admin].[AppUser] ([Id]),
    CONSTRAINT [FK_Notification_FormPermission] FOREIGN KEY ([FormId]) REFERENCES [config].[ClientForm] ([ID]),
    CONSTRAINT [FK_Notification_PredefinedQueries] FOREIGN KEY ([PredefinedQueryId]) REFERENCES [admin].[PredefinedQueries] ([ID]),
    CONSTRAINT [FK_Notification_Report] FOREIGN KEY ([ReportId]) REFERENCES [admin].[Report] ([ID]),
    CONSTRAINT [ModifiedBy] FOREIGN KEY ([ModifiedBy]) REFERENCES [admin].[AppUser] ([Id])
);

