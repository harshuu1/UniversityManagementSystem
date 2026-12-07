CREATE TABLE [admin].[Language] (
    [ID]          INT            IDENTITY (1, 1) NOT NULL,
    [Name]        NVARCHAR (100) NOT NULL,
    [LastUpdated] DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);

