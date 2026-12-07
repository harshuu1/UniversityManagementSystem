CREATE TABLE [admin].[ImportProfile] (
    [ID]           INT            IDENTITY (1, 1) NOT NULL,
    [Name]         NVARCHAR (255) NOT NULL,
    [TableId]      INT            NOT NULL,
    [ProfileType]  INT            DEFAULT ((1)) NOT NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_dbo_ImportProfile_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);

