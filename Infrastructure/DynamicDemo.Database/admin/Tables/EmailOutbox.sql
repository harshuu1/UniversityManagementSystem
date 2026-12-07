CREATE TABLE [admin].[EmailOutbox] (
    [ID]            INT            IDENTITY (1, 1) NOT NULL,
    [UserId]        INT            NULL,
    [Email]         NVARCHAR (256) NOT NULL,
    [Subject]       NVARCHAR (500) NOT NULL,
    [PayloadJson]   NVARCHAR (MAX) NOT NULL,
    [Status]        NVARCHAR (20)  CONSTRAINT [DF_EmailOutbox_Status] DEFAULT (N'Pending') NOT NULL,
    [AttemptCount]  INT            CONSTRAINT [DF_EmailOutbox_AttemptCount] DEFAULT ((0)) NOT NULL,
    [NextAttemptAt] DATETIME2 (7)  CONSTRAINT [DF_EmailOutbox_NextAttemptAt] DEFAULT (sysutcdatetime()) NOT NULL,
    [CreatedAt]     DATETIME2 (7)  CONSTRAINT [DF_EmailOutbox_CreatedAt] DEFAULT (sysutcdatetime()) NOT NULL,
    [LockedUntil]   DATETIME2 (7)  NULL,
    [SentAt]        DATETIME2 (7)  NULL,
    [LastError]     NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_EmailOutbox] PRIMARY KEY CLUSTERED ([ID] ASC)
);

