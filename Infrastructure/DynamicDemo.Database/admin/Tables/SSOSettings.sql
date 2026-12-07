CREATE TABLE [admin].[SSOSettings] (
    [Id]                           INT            IDENTITY (1, 1) NOT NULL,
    [CertificateStoreLocation]     NVARCHAR (100) NULL,
    [CertificateThumbprint]        NVARCHAR (200) NULL,
    [ApplySingleSignOnForAllUsers] BIT            DEFAULT ((0)) NOT NULL,
    [AllowCustomUrlLogin]          BIT            DEFAULT ((0)) NOT NULL,
    [Password]                     NVARCHAR (MAX) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

