CREATE TABLE [admin].[Link] (
    [id]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (100) NULL,
    [Url]          VARCHAR (255) NULL,
    [ToolTip]      VARCHAR (255) NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      CONSTRAINT [DF_dbo_Link_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT           NULL,
    [ModifiedDate] DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([id] ASC),
    CONSTRAINT [FK_Link_AppUser] FOREIGN KEY ([CreatedBy]) REFERENCES [admin].[AppUser] ([Id]),
    CONSTRAINT [FK_Link_AppUser1] FOREIGN KEY ([ModifiedBy]) REFERENCES [admin].[AppUser] ([Id])
);

