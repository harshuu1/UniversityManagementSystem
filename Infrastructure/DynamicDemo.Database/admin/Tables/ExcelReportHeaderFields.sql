CREATE TABLE [admin].[ExcelReportHeaderFields] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [ExcelConfigId] INT            NOT NULL,
    [FieldName]     NVARCHAR (500) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_HeaderFields_Config] FOREIGN KEY ([ExcelConfigId]) REFERENCES [admin].[ExcelReportConfig] ([Id]) ON DELETE CASCADE
);

