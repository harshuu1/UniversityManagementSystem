CREATE TABLE [admin].[EmailLog] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [UserId]       INT            NULL,
    [EmailTo]      NVARCHAR (255) NOT NULL,
    [Subject]      NVARCHAR (500) NULL,
    [Status]       NVARCHAR (50)  NULL,
    [ErrorMessage] NVARCHAR (MAX) NULL,
    [SentAt]       DATETIME2 (7)  DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

