CREATE TABLE [admin].[DataProtectionKeys] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [FriendlyName] NVARCHAR (450) NOT NULL,
    [Xml]          NVARCHAR (MAX) NOT NULL,
    [CreatedDate]  DATETIME2 (7)  DEFAULT (getutcdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

