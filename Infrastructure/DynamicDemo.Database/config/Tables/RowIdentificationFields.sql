CREATE TABLE [config].[RowIdentificationFields] (
    [ID]                INT      IDENTITY (1, 1) NOT NULL,
    [TableDefinationID] INT      NOT NULL,
    [FieldDefinationID] INT      NOT NULL,
    [CreatedDate]       DATETIME DEFAULT (getdate()) NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    FOREIGN KEY ([TableDefinationID]) REFERENCES [config].[TableDefination] ([ID])
);

