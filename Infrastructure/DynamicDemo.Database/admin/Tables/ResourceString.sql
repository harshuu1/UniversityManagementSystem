CREATE TABLE [admin].[ResourceString] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [ResourceTypeId] INT            NOT NULL,
    [Resourcestring] NVARCHAR (255) NOT NULL,
    [Translation]    NVARCHAR (255) NULL,
    [LanguageId]     INT            NOT NULL,
    [CreatedBy]      INT            NULL,
    [CreatedDate]    DATETIME       CONSTRAINT [DF_dbo_ResourceString_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]     INT            NULL,
    [ModifiedDate]   DATETIME       NULL,
    CONSTRAINT [PK__Fields__3214EC0721DCDFE9] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_ResourceString_Language] FOREIGN KEY ([LanguageId]) REFERENCES [admin].[Language] ([ID]),
    CONSTRAINT [FK_ResourceString_ResourceType] FOREIGN KEY ([ResourceTypeId]) REFERENCES [admin].[ResourceType] ([ID])
);

