CREATE TABLE [admin].[XmlIntegrationHeader] (
    [Id]                       INT            IDENTITY (1, 1) NOT NULL,
    [Name]                     NVARCHAR (255) NULL,
    [Description]              NVARCHAR (MAX) NULL,
    [SftpFolder]               NVARCHAR (500) NULL,
    [FileName]                 NVARCHAR (255) NULL,
    [TaskEnabled]              BIT            DEFAULT ((0)) NULL,
    [FtpHostName]              NVARCHAR (255) NULL,
    [FtpUserName]              NVARCHAR (255) NULL,
    [FtpPasswordOrKeyFile]     NVARCHAR (255) NULL,
    [StartDate]                DATETIME       NULL,
    [CreatedDate]              DATETIME       DEFAULT (sysdatetime()) NULL,
    [ModifiedDate]             DATETIME       NULL,
    [RecurrenceRule]           NVARCHAR (MAX) NULL,
    [HeaderEntity]             NVARCHAR (255) NULL,
    [LocationType]             INT            NULL,
    [NetworkFolder]            NVARCHAR (500) NULL,
    [ModifiedBy]               INT            NULL,
    [CreatedBy]                INT            NULL,
    [RecurrenceRuleForProcess] VARCHAR (255)  NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

