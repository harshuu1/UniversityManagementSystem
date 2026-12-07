CREATE TABLE [admin].[FileIntegrationDetail] (
    [ID]                    INT            IDENTITY (1, 1) NOT NULL,
    [HeaderConfigurationID] INT            NULL,
    [FileFieldName]         NVARCHAR (255) NULL,
    [CreatedBy]             INT            NULL,
    [CreatedDate]           DATETIME       CONSTRAINT [DF_FileIntegrationDetail_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]            INT            NULL,
    [ModifiedDate]          DATETIME       NULL,
    [FieldDefinitionID]     INT            NULL,
    [QueryFieldName]        NVARCHAR (50)  NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Header_Detail] FOREIGN KEY ([HeaderConfigurationID]) REFERENCES [admin].[FileIntegrationHeader] ([ID])
);

