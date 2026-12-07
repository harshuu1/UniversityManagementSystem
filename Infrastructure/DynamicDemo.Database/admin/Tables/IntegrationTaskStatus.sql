CREATE TABLE [admin].[IntegrationTaskStatus] (
    [ID]                          INT          IDENTITY (1, 1) NOT NULL,
    [IntegrationID]               INT          NULL,
    [Integration_Runtime]         DATETIME     NULL,
    [Integration_Last_Runtime]    DATETIME     NULL,
    [Integration_Last_Run_Status] VARCHAR (50) NULL,
    [Executed]                    BIT          NULL,
    [IntegrationType]             INT          NULL,
    CONSTRAINT [PK_IntegrationTaskStatus] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_IntegrationTaskStatus_IntegrationTypes] FOREIGN KEY ([IntegrationType]) REFERENCES [admin].[IntegrationTypes] ([Id])
);

