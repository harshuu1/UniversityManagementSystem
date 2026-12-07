CREATE TABLE [admin].[Documents] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [Name]         NVARCHAR (255) NOT NULL,
    [Description]  NVARCHAR (MAX) NULL,
    [FileName]     NVARCHAR (500) NOT NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_Documents_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    [FormId]       INT            NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

