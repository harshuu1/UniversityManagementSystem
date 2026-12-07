CREATE TABLE [admin].[ReportRole] (
    [ID]           INT      IDENTITY (1, 1) NOT NULL,
    [ReportId]     INT      NOT NULL,
    [RoleId]       INT      NULL,
    [CreatedBy]    INT      NULL,
    [CreatedDate]  DATETIME DEFAULT (getutcdate()) NULL,
    [ModifiedBy]   INT      NULL,
    [ModifiedDate] DATETIME NULL,
    CONSTRAINT [FK_ReportRole_Report] FOREIGN KEY ([ReportId]) REFERENCES [admin].[Report] ([ID]),
    CONSTRAINT [FK_ReportRole_Role] FOREIGN KEY ([RoleId]) REFERENCES [admin].[Role] ([ID])
);

