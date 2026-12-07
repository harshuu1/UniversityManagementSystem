CREATE TABLE [admin].[ImportProfileField] (
    [ID]           INT            IDENTITY (1, 1) NOT NULL,
    [ProfileId]    INT            NOT NULL,
    [FieldId]      INT            NOT NULL,
    [FieldName]    NVARCHAR (255) NOT NULL,
    [TabIndex]     INT            NULL,
    [CreatedBy]    INT            NULL,
    [CreatedDate]  DATETIME       CONSTRAINT [DF_dbo_ImportProfileField_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT            NULL,
    [ModifiedDate] DATETIME       NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);

