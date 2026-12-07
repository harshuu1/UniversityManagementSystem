CREATE TABLE [config].[TableDefination] (
    [ID]             INT           IDENTITY (1, 1) NOT NULL,
    [Name]           VARCHAR (128) NULL,
    [ProjectId]      INT           NULL,
    [ClientId]       INT           NULL,
    [CreatedBy]      INT           NULL,
    [CreatedDate]    DATETIME      CONSTRAINT [DF_TableDefination_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]     INT           NULL,
    [ModifiedDate]   DATETIME      NULL,
    [IsHierarchical] BIT           CONSTRAINT [DF_TableDefination_IsHierarchical] DEFAULT ((0)) NULL,
    [ParentId]       INT           NULL,
    [PrimaryKeyType] INT           NULL,
    CONSTRAINT [PK__TableDef__3214EC078854D8BD] PRIMARY KEY CLUSTERED ([ID] ASC)
);

