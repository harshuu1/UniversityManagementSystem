CREATE TABLE [config].[PrimaryKeyType] (
    [ID]           INT           IDENTITY (1, 1) NOT NULL,
    [Name]         VARCHAR (100) NULL,
    [Type]         VARCHAR (50)  NULL,
    [CreatedBy]    INT           NULL,
    [CreatedDate]  DATETIME      CONSTRAINT [DF_PrimaryKeyType_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT           NULL,
    [ModifiedDate] DATETIME      NULL,
    CONSTRAINT [PK_PrimaryKeyType] PRIMARY KEY CLUSTERED ([ID] ASC)
);

