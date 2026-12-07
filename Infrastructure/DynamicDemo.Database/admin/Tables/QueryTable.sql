CREATE TABLE [admin].[QueryTable] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [Name]         NVARCHAR (100) NOT NULL,
    [Query]        NVARCHAR (MAX) NOT NULL,
    [Description]  NVARCHAR (255) NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_QueryTable_CreatedDate] DEFAULT (getutcdate()) NULL,
    [CreatedBy]    INT            NOT NULL,
    [ModifiedDate] DATETIME       NULL,
    [ModifiedBy]   INT            NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

