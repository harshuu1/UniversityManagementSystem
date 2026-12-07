CREATE TABLE [admin].[Kpi] (
    [Id]                INT            IDENTITY (1, 1) NOT NULL,
    [CreatedBy]         INT            NULL,
    [ModifiedBy]        NVARCHAR (255) NULL,
    [CreatedDate]       DATETIME       CONSTRAINT [DF_Kpi_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedDate]      DATETIME       NULL,
    [KPITitle]          VARCHAR (100)  NULL,
    [GoalValue]         INT            NULL,
    [Threshold]         INT            NULL,
    [ActualValue]       INT            NULL,
    [DisplayName]       VARCHAR (200)  NULL,
    [PredefinedQueryId] INT            NULL,
    [LinkedReportId]    INT            NULL,
    [LinkedFormId]      INT            NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Kpi_Form] FOREIGN KEY ([LinkedFormId]) REFERENCES [config].[ClientForm] ([ID]),
    CONSTRAINT [FK_Kpi_PredefinedQueries] FOREIGN KEY ([PredefinedQueryId]) REFERENCES [admin].[PredefinedQueries] ([ID]),
    CONSTRAINT [FK_Kpi_Report] FOREIGN KEY ([LinkedReportId]) REFERENCES [admin].[Report] ([ID])
);

