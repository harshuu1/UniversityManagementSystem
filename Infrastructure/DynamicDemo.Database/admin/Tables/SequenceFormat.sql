CREATE TABLE [admin].[SequenceFormat] (
    [Id]                     INT            IDENTITY (1, 1) NOT NULL,
    [SequenceName]           NVARCHAR (100) NOT NULL,
    [FormatPrefix]           NVARCHAR (50)  NULL,
    [SequentialCounter]      INT            NOT NULL,
    [FormatSuffix]           NVARCHAR (50)  NULL,
    [PaddingCharacter]       NVARCHAR (50)  NULL,
    [PaddingCharacterLength] INT            NULL,
    [AddYearPrefix]          BIT            DEFAULT ((0)) NOT NULL,
    [ResetWhenYearChanges]   BIT            DEFAULT ((0)) NOT NULL,
    [StartValue]             INT            NULL,
    [CreatedBy]              INT            NULL,
    [CreatedDate]            DATETIME       CONSTRAINT [DF_dbo_SequenceFormat_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]             INT            NULL,
    [ModifiedDate]           DATETIME       NULL,
    [SequenceType]           INT            NULL,
    [LastGeneratedYear]      INT            NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

