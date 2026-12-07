CREATE TABLE [admin].[RestPushIntegrationDetail] (
    [ID]                   INT            IDENTITY (1, 1) NOT NULL,
    [HeaderID]             INT            NULL,
    [RequestParam]         VARCHAR (MAX)  NULL,
    [HeaderFieldID]        INT            NULL,
    [CreatedBy]            INT            NULL,
    [CreatedDate]          DATETIME       CONSTRAINT [DF_dbo_RestPushIntegrationDetail_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]           INT            NULL,
    [ModifiedDate]         DATETIME       NULL,
    [QueryFieldName]       VARCHAR (250)  NULL,
    [DetailEntityId]       INT            NULL,
    [DetailFieldID]        INT            NULL,
    [DetailObjectName]     NVARCHAR (50)  NULL,
    [DetailQueryFieldName] NVARCHAR (250) NULL,
    [DetailQueryId]        INT            NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_RestPushIntegrationDetail_RestPushIntegrationHeader] FOREIGN KEY ([HeaderID]) REFERENCES [admin].[RestPushIntegrationHeader] ([ID]) ON DELETE CASCADE
);

