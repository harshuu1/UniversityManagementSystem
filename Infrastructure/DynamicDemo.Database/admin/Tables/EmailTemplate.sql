CREATE TABLE [admin].[EmailTemplate] (
    [ID]            INT            IDENTITY (1, 1) NOT NULL,
    [Name]          VARCHAR (128)  NULL,
    [Description]   VARCHAR (MAX)  NULL,
    [Subject]       VARCHAR (128)  NULL,
    [Recipients]    VARCHAR (4096) NULL,
    [Body]          VARCHAR (MAX)  NULL,
    [CreatedBy]     INT            NULL,
    [CreatedDate]   DATETIME       CONSTRAINT [DF_EmailTemplate_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]    INT            NULL,
    [ModifiedDate]  DATETIME       NULL,
    [HeaderTableId] INT            NULL,
    [HeaderQueryId] INT            NULL,
    CONSTRAINT [PK__EmailTem__3214EC07DAFBA251] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_EmailTemplate_PredefinedQueries] FOREIGN KEY ([HeaderQueryId]) REFERENCES [admin].[PredefinedQueries] ([ID]) ON DELETE CASCADE
);

