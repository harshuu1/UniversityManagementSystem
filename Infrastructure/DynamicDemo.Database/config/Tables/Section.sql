CREATE TABLE [config].[Section] (
    [ID]           INT            IDENTITY (1, 1) NOT NULL,
    [TableId]      INT            NOT NULL,
    [Name]         VARCHAR (128)  NULL,
    [Order]        INT            NULL,
    [Description]  NVARCHAR (500) NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_dbo_Section_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    CONSTRAINT [PK_Section] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Section_TableId] FOREIGN KEY ([TableId]) REFERENCES [config].[TableDefination] ([ID])
);

