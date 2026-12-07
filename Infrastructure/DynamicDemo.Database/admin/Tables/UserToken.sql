CREATE TABLE [admin].[UserToken] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [UserId]      INT            NOT NULL,
    [Token]       NVARCHAR (500) NOT NULL,
    [ExpiryDate]  DATETIME       NOT NULL,
    [CreatedDate] DATETIME       CONSTRAINT [DF_UserToken_CreatedDate] DEFAULT (getutcdate()) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

