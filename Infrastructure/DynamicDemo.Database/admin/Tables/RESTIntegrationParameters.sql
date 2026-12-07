CREATE TABLE [admin].[RESTIntegrationParameters] (
    [ID]                   INT             IDENTITY (1, 1) NOT NULL,
    [HeaderID]             INT             NOT NULL,
    [ParameterType]        NVARCHAR (50)   NOT NULL,
    [ParameterName]        NVARCHAR (500)  NOT NULL,
    [ParameterValue]       NVARCHAR (MAX)  NULL,
    [RequestParameterType] NVARCHAR (50)   NULL,
    [DataType]             NVARCHAR (50)   NULL,
    [IsRequired]           BIT             DEFAULT ((0)) NULL,
    [SortOrder]            INT             DEFAULT ((0)) NULL,
    [Description]          NVARCHAR (1000) NULL,
    [GraphQLQuery]         NVARCHAR (MAX)  NULL,
    [GraphQLVariables]     NVARCHAR (MAX)  NULL,
    [DateType]             NVARCHAR (50)   NULL,
    [Offset]               INT             DEFAULT ((0)) NULL,
    [RawBodyType]          INT             NULL,
    [CreatedBy]            INT             NULL,
    [CreatedDate]          DATETIME        CONSTRAINT [DF_dbo_RESTIntegrationParameters_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]           INT             NULL,
    [ModifiedDate]         DATETIME        NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_RESTIntegrationParameters_RestPullIntegrationHeader] FOREIGN KEY ([HeaderID]) REFERENCES [admin].[RestPullIntegrationHeader] ([ID]) ON DELETE CASCADE
);

