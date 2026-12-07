CREATE TABLE [admin].[OtpCode] (
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [UserId]    INT            NOT NULL,
    [Recipient] NVARCHAR (100) NOT NULL,
    [CodeHash]  NVARCHAR (64)  NOT NULL,
    [Channel]   NVARCHAR (10)  NOT NULL,
    [ExpiresAt] DATETIME2 (7)  NOT NULL,
    [IsUsed]    BIT            DEFAULT ((0)) NOT NULL,
    [CreatedAt] DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    CONSTRAINT [PK_OtpCode] PRIMARY KEY CLUSTERED ([Id] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_OtpCode_ExpiresAt]
    ON [admin].[OtpCode]([ExpiresAt] ASC, [IsUsed] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_OtpCode_UserId_Active]
    ON [admin].[OtpCode]([UserId] ASC, [IsUsed] ASC, [ExpiresAt] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_OtpCode_Recipient_Active]
    ON [admin].[OtpCode]([Recipient] ASC, [IsUsed] ASC, [ExpiresAt] ASC)
    INCLUDE([Id], [UserId], [CodeHash], [Channel]);

