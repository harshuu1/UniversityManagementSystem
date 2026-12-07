CREATE TABLE [admin].[Importer] (
    [Id]                INT             IDENTITY (1, 1) NOT NULL,
    [ProfileId]         INT             NOT NULL,
    [StatusId]          INT             NOT NULL,
    [FileContent]       VARBINARY (MAX) NULL,
    [RejectFileContent] VARBINARY (MAX) NULL,
    [FileName]          VARCHAR (MAX)   NULL,
    [StartDate]         DATETIME        NULL,
    [EndDate]           DATETIME        NULL,
    [CreatedDate]       DATETIME        CONSTRAINT [DF_dbo_Importer_CreatedDate] DEFAULT (getutcdate()) NULL,
    [CreatedBy]         INT             NULL,
    [ModifiedBy]        INT             NULL,
    [ModifiedDate]      DATETIME        NULL,
    CONSTRAINT [PK_Importer] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Importer_AppUser] FOREIGN KEY ([CreatedBy]) REFERENCES [admin].[AppUser] ([Id]),
    CONSTRAINT [FK_Importer_AppUser1] FOREIGN KEY ([ModifiedBy]) REFERENCES [admin].[AppUser] ([Id]),
    CONSTRAINT [FK_Importer_Status] FOREIGN KEY ([StatusId]) REFERENCES [admin].[Status] ([Id])
);

