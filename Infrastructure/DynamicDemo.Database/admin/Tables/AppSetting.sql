CREATE TABLE [admin].[AppSetting] (
    [ID]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (128) NULL,
    [Value]        INT           NULL,
    [Description]  VARCHAR (MAX) NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      CONSTRAINT [DF_AppSetting_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT           NULL,
    [ModifiedDate] DATETIME      NULL,
    CONSTRAINT [PK__Appsetti__3214EC076E1128B0] PRIMARY KEY CLUSTERED ([ID] ASC)
);

