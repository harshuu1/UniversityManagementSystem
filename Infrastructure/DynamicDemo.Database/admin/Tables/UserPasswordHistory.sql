CREATE TABLE [admin].[UserPasswordHistory] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [UserId]      INT            NOT NULL,
    [OldPassword] NVARCHAR (MAX) NOT NULL,
    [ChangedDate] DATETIME       DEFAULT (getdate()) NOT NULL,
    [CreatedBy]   NVARCHAR (100) NULL,
    [CreatedDate] DATETIME       CONSTRAINT [DF_UserPasswordHistory_CreatedDate] DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UserPasswordHistory_AppUser_UserId] FOREIGN KEY ([UserId]) REFERENCES [admin].[AppUser] ([Id])
);

