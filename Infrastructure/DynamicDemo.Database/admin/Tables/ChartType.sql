CREATE TABLE [admin].[ChartType] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [Name]         NVARCHAR (100) NOT NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_ChartType_CreatedDate] DEFAULT (getutcdate()) NULL,
    [CreatedBy]    INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    [ModifiedBy]   INT            NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

