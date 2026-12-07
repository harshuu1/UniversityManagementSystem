CREATE TABLE [config].[FieldType] (
    [ID]            INT           IDENTITY (1, 1) NOT NULL,
    [Name]          VARCHAR (128) NULL,
    [CreatedBy]     INT           NULL,
    [CreatedDate]   DATETIME      CONSTRAINT [DF_FieldType_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]    INT           NULL,
    [ModifiedDate]  DATETIME      NULL,
    [ControlTypeId] INT           NULL,
    [DisplayName]   VARCHAR (128) NULL,
    CONSTRAINT [PK__FieldTyp__3214EC07DCD66F64] PRIMARY KEY CLUSTERED ([ID] ASC)
);

