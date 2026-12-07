CREATE TABLE [admin].[Integrations] (
    [ID]                   INT           IDENTITY (1, 1) NOT NULL,
    [IntegrationDirection] NVARCHAR (20) NOT NULL,
    [CreatedBy]            INT           NULL,
    [CreatedDate]          DATETIME      CONSTRAINT [DF_Integrations_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]           INT           NULL,
    [ModifiedDate]         DATETIME      NULL,
    [IntegrationTypeId]    INT           NOT NULL,
    CONSTRAINT [PK__Integrat__3214EC270A2A6ACB] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK__Integrati__Integ__531856C7] FOREIGN KEY ([IntegrationTypeId]) REFERENCES [admin].[IntegrationTypes] ([Id])
);

