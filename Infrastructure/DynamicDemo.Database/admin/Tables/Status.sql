CREATE TABLE [admin].[Status] (
    [Id]           INT          IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (50) NOT NULL,
    [CreatedBy]    INT          NULL,
    [CreatedDate]  DATETIME     CONSTRAINT [DF_dbo_Status_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT          NULL,
    [ModifiedDate] DATETIME     NULL,
    CONSTRAINT [PK_Status] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Status_AppUser] FOREIGN KEY ([ModifiedBy]) REFERENCES [admin].[AppUser] ([Id]),
    CONSTRAINT [FK_Status_AppUser1] FOREIGN KEY ([CreatedBy]) REFERENCES [admin].[AppUser] ([Id])
);

