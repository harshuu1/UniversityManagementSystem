CREATE TABLE [config].[ControlType] (
    [ID]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (128) NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      CONSTRAINT [DF_dbo_ControlType_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT           NULL,
    [ModifiedDate] DATETIME      NULL,
    CONSTRAINT [PK_ControlType] PRIMARY KEY CLUSTERED ([ID] ASC)
);

