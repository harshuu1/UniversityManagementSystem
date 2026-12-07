CREATE TABLE [admin].[EmailTemplateDetailTables] (
    [Id]              INT      IDENTITY (1, 1) NOT NULL,
    [EmailTemplateId] INT      NOT NULL,
    [DetailTableId]   INT      NULL,
    [CreatedBy]       INT      NULL,
    [CreatedDate]     DATETIME NULL,
    [DetailQueryId]   INT      NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_EmailTemplateDetailTables_Template] FOREIGN KEY ([EmailTemplateId]) REFERENCES [admin].[EmailTemplate] ([ID]) ON DELETE CASCADE
);

