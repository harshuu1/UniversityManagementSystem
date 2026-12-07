CREATE TABLE [admin].[KpiMesurement] (
    [Id]           INT            IDENTITY (1, 1) NOT NULL,
    [CreatedBy]    INT            NULL,
    [ModifiedBy]   NVARCHAR (255) NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_KpiMesurement_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedDate] DATETIME       NULL,
    [KpiId]        INT            NULL,
    [ActualValue]  INT            NULL,
    [MeasureDate]  DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK__KpiMesure__KpiId__0F624AF8] FOREIGN KEY ([KpiId]) REFERENCES [admin].[Kpi] ([Id]) ON DELETE CASCADE ON UPDATE CASCADE
);

