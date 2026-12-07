CREATE TABLE [admin].[RESTPushIntegrationImportLog] (
    [ID]                  BIGINT        IDENTITY (1, 1) NOT NULL,
    [IntegrationHeaderID] INT           NULL,
    [LogMessage]          VARCHAR (MAX) NULL,
    [LogData]             VARCHAR (MAX) NULL,
    [LogDate]             DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);

