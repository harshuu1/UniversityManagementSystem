CREATE TABLE [admin].[IntegrationImportLog] (
    [ID]                  BIGINT        IDENTITY (1, 1) NOT NULL,
    [IntegrationHeaderID] INT           NULL,
    [LogMessage]          VARCHAR (MAX) NULL,
    [LogData]             VARCHAR (MAX) NULL,
    [LogDate]             DATETIME      NULL,
    [IntegrationStatusId] INT           NULL,
    CONSTRAINT [PK_IntegrationImportLog] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_IntegrationImportLog_IntegrationTaskStatus] FOREIGN KEY ([IntegrationStatusId]) REFERENCES [admin].[IntegrationTaskStatus] ([ID])
);

