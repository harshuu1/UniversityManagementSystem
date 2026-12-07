CREATE TABLE [admin].[PdfReportConfiguration] (
    [ID]                          INT            IDENTITY (1, 1) NOT NULL,
    [Name]                        NVARCHAR (255) NOT NULL,
    [UploadReport]                NVARCHAR (500) NOT NULL,
    [ContinuationReportFilePath]  NVARCHAR (500) NULL,
    [MaxDetailRecordsFirstPage]   INT            NULL,
    [ContinuationPageDetailCount] INT            NULL,
    [CreatedBy]                   INT            NULL,
    [CreatedDate]                 DATETIME       NULL,
    [ModifiedBy]                  INT            NULL,
    [ModifiedDate]                DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);

