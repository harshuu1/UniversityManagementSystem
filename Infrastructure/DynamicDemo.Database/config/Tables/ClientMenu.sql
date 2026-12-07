CREATE TABLE [config].[ClientMenu] (
    [ID]                INT            IDENTITY (1, 1) NOT NULL,
    [Name]              VARCHAR (MAX)  NULL,
    [Description]       VARCHAR (MAX)  NULL,
    [ParentID]          INT            NULL,
    [CreatedBy]         VARCHAR (MAX)  NULL,
    [CreatedDate]       DATETIME       CONSTRAINT [DF_dbo_ClientMenu_CreatedDate] DEFAULT (getutcdate()) NULL,
    [ModifiedBy]        VARCHAR (MAX)  NULL,
    [ModifiedDate]      DATETIME       NULL,
    [FormPath]          VARCHAR (MAX)  NULL,
    [ClientId]          INT            NULL,
    [ProjectId]         INT            NULL,
    [FormId]            INT            NULL,
    [MenuIcon]          VARCHAR (MAX)  NULL,
    [IsCardView]        BIT            NULL,
    [IsClientMenu]      BIT            CONSTRAINT [DF__ClientMen__IsCli__3A4CA8FD] DEFAULT ((0)) NULL,
    [InOrder]           INT            CONSTRAINT [DF_ClientMenu_InOrder] DEFAULT ((0)) NULL,
    [ImportProfilePath] NVARCHAR (MAX) NULL,
    [ImportProfile]     BIT            NULL,
    [TableId]           INT            NULL,
    [IconPath]          VARCHAR (500)  NULL,
    CONSTRAINT [PK__ClientMe__3214EC2779A25C6E] PRIMARY KEY CLUSTERED ([ID] ASC)
);

