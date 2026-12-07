CREATE TABLE [admin].[MenuPermission] (
    [Id]               INT IDENTITY (1, 1) NOT NULL,
    [PermissionRoleId] INT NOT NULL,
    [MenuId]           INT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_MenuPermission_Role] FOREIGN KEY ([PermissionRoleId]) REFERENCES [admin].[Role] ([ID])
);

