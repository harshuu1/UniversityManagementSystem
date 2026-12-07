CREATE TABLE [admin].[SSOConfiguration] (
    [Id]                       INT            IDENTITY (1, 1) NOT NULL,
    [Name]                     NVARCHAR (150) NOT NULL,
    [IDPUrl]                   NVARCHAR (500) NOT NULL,
    [SSOServiceUrl]            NVARCHAR (500) NOT NULL,
    [SSOImagePath]             NVARCHAR (500) NULL,
    [CertificateFileName]      NVARCHAR (500) NULL,
    [IsSignAuthRequest]        BIT            DEFAULT ((0)) NOT NULL,
    [IsSignLogoutRequest]      BIT            DEFAULT ((0)) NOT NULL,
    [WantAssertionSigned]      BIT            DEFAULT ((0)) NOT NULL,
    [WantAssertionEncrypted]   BIT            DEFAULT ((0)) NOT NULL,
    [WantLogoutResponseSigned] BIT            DEFAULT ((0)) NOT NULL,
    [IsEnable]                 BIT            DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

