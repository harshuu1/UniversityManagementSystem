CREATE TABLE [admin].[ResourceType] (
    [ID]               INT           IDENTITY (1, 1) NOT NULL,
    [ResourceTypeName] NVARCHAR (50) NOT NULL,
    [Description]      NVARCHAR (50) NULL,
    [CreatedBy]        VARCHAR (100) NULL,
    [CreatedDate]      DATETIME      CONSTRAINT [DF_ResourceType_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]       VARCHAR (100) NULL,
    [ModifiedDate]     DATETIME      NULL,
    CONSTRAINT [PK__Type__3214EC272EDE7BA1] PRIMARY KEY CLUSTERED ([ID] ASC)
);

