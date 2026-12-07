CREATE TABLE [admin].[PredefinedQueryDetails] (
    [Id]            INT      IDENTITY (1, 1) NOT NULL,
    [HeaderQueryId] INT      NOT NULL,
    [DetailQueryId] INT      NOT NULL,
    [SortOrder]     INT      NULL,
    [CreatedDate]   DATETIME DEFAULT (getdate()) NULL,
    [CreatedBy]     INT      NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_PredefinedQueryDetails_Detail] FOREIGN KEY ([DetailQueryId]) REFERENCES [admin].[PredefinedQueries] ([ID]),
    CONSTRAINT [FK_PredefinedQueryDetails_Header] FOREIGN KEY ([HeaderQueryId]) REFERENCES [admin].[PredefinedQueries] ([ID])
);

