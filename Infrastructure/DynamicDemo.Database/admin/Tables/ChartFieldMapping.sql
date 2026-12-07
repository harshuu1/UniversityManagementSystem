CREATE TABLE [admin].[ChartFieldMapping] (
    [Id]                   INT           IDENTITY (1, 1) NOT NULL,
    [ChartConfigurationId] INT           NOT NULL,
    [QueryFieldName]       VARCHAR (200) NOT NULL,
    [CreatedDate]          DATETIME      CONSTRAINT [DF_dbo_ChartFieldMapping_CreatedDate] DEFAULT (getutcdate()) NULL,
    [CreatedBy]            INT           NULL,
    [ModifiedBy]           INT           NULL,
    [ModifiedDate]         DATETIME      NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

