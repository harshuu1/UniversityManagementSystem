CREATE TABLE [admin].[PdfReportControlMapping] (
    [ID]             INT            IDENTITY (1, 1) NOT NULL,
    [ReportId]       INT            NOT NULL,
    [EntityId]       INT            NULL,
    [DetailEntityId] INT            NULL,
    [QueryId]        INT            NULL,
    [DetailQueryId]  INT            NULL,
    [PdfFieldName]   NVARCHAR (200) NULL,
    [EntityFieldId]  INT            NULL,
    [DetailFieldId]  INT            NULL,
    [CreatedDate]    DATETIME       NULL,
    [QueryFieldName] NVARCHAR (255) NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_PdfReportControlMapping_Report] FOREIGN KEY ([ReportId]) REFERENCES [admin].[PdfReportConfiguration] ([ID])
);

