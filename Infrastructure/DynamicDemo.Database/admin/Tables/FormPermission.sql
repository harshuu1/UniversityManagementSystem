CREATE TABLE [admin].[FormPermission] (
    [ID]          INT          IDENTITY (1, 1) NOT NULL,
    [Formid]      INT          NOT NULL,
    [IsEdit]      BIT          NULL,
    [IsDelete]    BIT          NULL,
    [IsView]      BIT          NULL,
    [RoleId]      INT          NOT NULL,
    [FormName]    VARCHAR (50) NULL,
    [CreatedBy]   NCHAR (100)  NULL,
    [CreatedDate] DATETIME     CONSTRAINT [DF_dbo_FormPermission_CreatedDate] DEFAULT (getutcdate()) NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_FormPermission_ClientForm] FOREIGN KEY ([Formid]) REFERENCES [config].[ClientForm] ([ID])
);

