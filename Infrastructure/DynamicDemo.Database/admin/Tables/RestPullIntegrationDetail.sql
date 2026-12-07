CREATE TABLE [admin].[RestPullIntegrationDetail] (
    [ID]                           INT           IDENTITY (1, 1) NOT NULL,
    [HeaderID]                     INT           NULL,
    [ResponseField]                VARCHAR (MAX) NULL,
    [CreatedBy]                    INT           NULL,
    [CreatedDate]                  DATETIME      CONSTRAINT [DF_dbo_RestPullIntegrationDetail_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]                   INT           NULL,
    [ModifiedDate]                 DATETIME      NULL,
    [HeaderTableFieldDefaultValue] VARCHAR (MAX) NULL,
    [DetailTableFieldDefaultValue] VARCHAR (MAX) NULL,
    [DetailTableId]                INT           NULL,
    [EntityFieldId]                INT           NULL,
    [DetailEntityFieldId]          INT           NULL,
    [DetailObjectName]             NVARCHAR (50) NULL,
    CONSTRAINT [PK_RestPullIntegrationFrameworkDetail] PRIMARY KEY CLUSTERED ([ID] ASC)
);

