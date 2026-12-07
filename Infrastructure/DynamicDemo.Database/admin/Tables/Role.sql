CREATE TABLE [admin].[Role] (
    [ID]                 INT           IDENTITY (1, 1) NOT NULL,
    [Name]               VARCHAR (128) NOT NULL,
    [CreatedBy]          INT           NULL,
    [CreatedDate]        DATETIME      CONSTRAINT [DF__Role__CreatedDat__3F115E1A] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]         INT           NULL,
    [ModifiedDate]       DATETIME      NULL,
    [Description]        VARCHAR (MAX) NULL,
    [DashboardProfileId] INT           NULL,
    [IsAdministrator]    BIT           CONSTRAINT [DF__Role__IsAdminist__0697FACD] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_Role_ID] PRIMARY KEY CLUSTERED ([ID] ASC),
    CONSTRAINT [FK_Role_DashboardProfile] FOREIGN KEY ([DashboardProfileId]) REFERENCES [admin].[DashboardProfile] ([Id])
);

