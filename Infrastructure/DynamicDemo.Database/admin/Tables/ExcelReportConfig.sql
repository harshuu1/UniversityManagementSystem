CREATE TABLE [admin].[ExcelReportConfig] (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [ReportName]    NVARCHAR (200) NOT NULL,
    [Description]   NVARCHAR (MAX) NULL,
    [HeaderQueryId] INT            NOT NULL,
    [CreatedDate]   DATETIME       DEFAULT (getdate()) NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

