CREATE TABLE [admin].[PredefinedQueries] (
    [ID]               INT           IDENTITY (1, 1) NOT NULL,
    [Name]             VARCHAR (200) NULL,
    [UsageDescription] VARCHAR (MAX) NULL,
    [QueryDescription] VARCHAR (MAX) NULL,
    [DynamicQuery]     VARCHAR (MAX) NULL,
    [QueryTypeId]      INT           NULL,
    [PageOffSet]       INT           NULL,
    [PageSize]         INT           NULL,
    [StartDate]        DATETIME      NULL,
    [EndDate]          DATETIME      NULL,
    [CREATEDDATE]      DATETIME      CONSTRAINT [DF_dbo_PredefinedQueries_CREATEDDATE] DEFAULT (getutcdate()) NULL,
    [CREATEDBY]        INT           NULL,
    [MODIFIEDBY]       INT           NULL,
    [MODIFIEDDATE]     DATETIME      NULL,
    [ParentID]         INT           NULL,
    [QueryRole]        INT           NULL,
    CONSTRAINT [PK__Predefin__3214EC0775804224] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PredefinedQueries_QueryType] FOREIGN KEY ([QueryTypeId]) REFERENCES [admin].[QueryType] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE
);

