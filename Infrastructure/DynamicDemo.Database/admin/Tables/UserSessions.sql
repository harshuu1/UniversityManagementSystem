CREATE TABLE [admin].[UserSessions] (
    [SessionId]        UNIQUEIDENTIFIER DEFAULT (newid()) NOT NULL,
    [UserId]           INT              NOT NULL,
    [JwtToken]         NVARCHAR (MAX)   NOT NULL,
    [CreatedDate]      DATETIME         DEFAULT (getutcdate()) NOT NULL,
    [ExpiryDate]       DATETIME         NOT NULL,
    [RememberMe]       BIT              DEFAULT ((0)) NOT NULL,
    [IpAddress]        NVARCHAR (50)    NULL,
    [UserAgent]        NVARCHAR (500)   NULL,
    [IsActive]         BIT              DEFAULT ((1)) NOT NULL,
    [LastAccessedDate] DATETIME         NULL,
    PRIMARY KEY CLUSTERED ([SessionId] ASC),
    CONSTRAINT [FK_UserSessions_AppUser] FOREIGN KEY ([UserId]) REFERENCES [admin].[AppUser] ([Id]) ON DELETE CASCADE
);

