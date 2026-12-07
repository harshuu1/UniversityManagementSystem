CREATE TABLE [admin].[ReportCategory] (
    [ID]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (128) NULL,
    [Description]  VARCHAR (MAX) NULL,
    [ParentId]     INT           NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      CONSTRAINT [DF_dbo_ReportCategory_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT           NULL,
    [ModifiedDate] DATETIME      NULL,
    CONSTRAINT [PK__ReportCa__3214EC07005F5F9A] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK__ReportCat__Paren__3E1D39E1] FOREIGN KEY ([ParentId]) REFERENCES [admin].[ReportCategory] ([ID])
);

