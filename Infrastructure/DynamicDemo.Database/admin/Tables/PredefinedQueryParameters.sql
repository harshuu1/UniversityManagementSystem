CREATE TABLE [admin].[PredefinedQueryParameters] (
    [ID]                  INT            IDENTITY (1, 1) NOT NULL,
    [PredefinedQueriesID] INT            NOT NULL,
    [ParamName]           NVARCHAR (100) NOT NULL,
    [FieldType]           INT            NOT NULL,
    [Description]         NVARCHAR (250) NULL,
    [DefaultValue]        NVARCHAR (500) NULL,
    [MissingParameter]    BIT            CONSTRAINT [DF__Predefine__Missi__19AACF41] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK__Predefin__3214EC273722C95A] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PredefinedQueryParameters_PredefinedQueries] FOREIGN KEY ([PredefinedQueriesID]) REFERENCES [admin].[PredefinedQueries] ([ID])
);

