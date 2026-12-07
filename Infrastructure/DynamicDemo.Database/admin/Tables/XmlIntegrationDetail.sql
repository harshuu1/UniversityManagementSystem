CREATE TABLE [admin].[XmlIntegrationDetail] (
    [ID]                    INT            IDENTITY (1, 1) NOT NULL,
    [HeaderConfigurationID] INT            NULL,
    [FileFieldName]         NVARCHAR (255) NULL,
    [FieldDefinitionID]     INT            NULL,
    [CreatedBy]             NVARCHAR (255) NULL,
    [CreatedDate]           DATETIME       CONSTRAINT [DF_XmlIntegrationDetail_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]            NVARCHAR (255) NULL,
    [ModifiedDate]          DATETIME       NULL,
    [IsActive]              BIT            DEFAULT ((1)) NULL,
    [DetailFieldId]         INT            NULL,
    [DetailEntity]          NVARCHAR (255) NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_XmlIntegrationDetail_XmlIntegrations] FOREIGN KEY ([HeaderConfigurationID]) REFERENCES [admin].[XmlIntegrationHeader] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE
);

