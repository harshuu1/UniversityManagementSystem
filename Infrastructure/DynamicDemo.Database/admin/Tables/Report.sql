CREATE TABLE [admin].[Report] (
    [ID]               INT            IDENTITY (1, 1) NOT NULL,
    [Name]             VARCHAR (128)  NULL,
    [Description]      VARCHAR (MAX)  NULL,
    [FileName]         VARCHAR (128)  NULL,
    [ReportCategoryId] INT            NULL,
    [CreatedBy]        INT            NULL,
    [CreatedDate]      DATETIME       CONSTRAINT [DF_Report_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]       INT            NULL,
    [ModifiedDate]     DATETIME       NULL,
    [ReportName]       NVARCHAR (MAX) NULL,
    [ReportType]       TINYINT        NULL,
    CONSTRAINT [PK__Report__3214EC0780EEC0D6] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK__Report__Category__3B40CD36] FOREIGN KEY ([ReportCategoryId]) REFERENCES [admin].[ReportCategory] ([ID])
);

