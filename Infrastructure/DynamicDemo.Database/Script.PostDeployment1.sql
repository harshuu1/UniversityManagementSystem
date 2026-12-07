-- Seed data for ROLE TABLE

IF NOT EXISTS (SELECT 1 FROM [admin].[Role] WHERE ID = 1)
BEGIN
    SET IDENTITY_INSERT [admin].[Role] ON;

    INSERT INTO [admin].[Role]
    (ID, Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate, Description, DashboardProfileId, IsAdministrator)
    VALUES
    (1, 'SuperAdmin', 1,
     '2025-07-01T06:57:50.363', 1, '2025-07-01T06:57:50.363',
     'This role created by default only default role with user.', NULL, 1);

    SET IDENTITY_INSERT [admin].[Role] OFF;
END





-- Seed data for APPUSER table
SET IDENTITY_INSERT [admin].[AppUser] ON;

-- Admin user - ID 1 is PROTECTED, tests must never touch it
IF NOT EXISTS (SELECT 1 FROM [admin].[AppUser] WHERE Id = 1)
BEGIN
    INSERT INTO [admin].[AppUser]
    (Id, FirstName, LastName, PhoneNo, Email, Password, CreatedBy, CreatedDate,
     ModifiedBy, ModifiedDate, RoleId, LastPasswordChanged, IsActive)
    VALUES
    (1, 'Preston', 'Castro', '+80909090877', 'admin@admin.com',
     'AQAAAAIAAYagAAAAECEfe8B1wKYOIVJ3d/lq1Leb/51XOrYlvYwN4EJ1cG5SCkbbq08iMnC+S5OhCb/JMg==',
     1, '2025-11-07T11:42:34.267',
     1, '2025-11-07T11:42:34.267',
     1, '2025-11-07T11:42:34.267', 1);
END

-- Test user for unit tests (Id = 9999)
-- Password: 123456 (same as admin user)
IF NOT EXISTS (SELECT 1 FROM [admin].[AppUser] WHERE Id = 9999)
BEGIN
    INSERT INTO [admin].[AppUser]
    (Id, FirstName, LastName, Email, PhoneNo, RoleId, IsActive, Password, CreatedBy, CreatedDate)
    VALUES
    (9999, 'Test', 'User', 'test@test.com', '+910000000000', 1, 1, 
     'AQAAAAIAAYagAAAAECEfe8B1wKYOIVJ3d/lq1Leb/51XOrYlvYwN4EJ1cG5SCkbbq08iMnC+S5OhCb/JMg==',
     1, GETUTCDATE());
END

SET IDENTITY_INSERT [admin].[AppUser] OFF;




-- Seed data for PasswordPolicy table
IF NOT EXISTS (SELECT 1 FROM [admin].[PasswordPolicy] WHERE id = 1)
BEGIN
    SET IDENTITY_INSERT [admin].[PasswordPolicy] ON;

    INSERT INTO [admin].[PasswordPolicy]
    (id, Duration, MinLength, MaxLength, Number, UpperCase, LowerCase, SpecialChar,
     LastPassword, CreatedDate, ModifiedDate, CreatedBy, ModifiedBy)
    VALUES
    (1, 90, 10, 15, 1, 1, 1, 1, 2, '2025-09-13T13:45:32.260', NULL, NULL, NULL);

    SET IDENTITY_INSERT [admin].[PasswordPolicy] OFF;
END




-- Seed data for Status table
SET IDENTITY_INSERT [admin].[Status] ON;

IF NOT EXISTS (SELECT 1 FROM [admin].[Status] WHERE Id = 1)
INSERT [admin].[Status] (Id, Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (1, 'Pending', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[Status] WHERE Id = 2)
INSERT [admin].[Status] (Id, Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (2, 'InProgress', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[Status] WHERE Id = 3)
INSERT [admin].[Status] (Id, Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (3, 'Rejected', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[Status] WHERE Id = 4)
INSERT [admin].[Status] (Id, Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (4, 'Failed', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[Status] WHERE Id = 5)
INSERT [admin].[Status] (Id, Name, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (5, 'Success', NULL, NULL, NULL, NULL);

SET IDENTITY_INSERT [admin].[Status] OFF;




-- Seed data for FieldType table
SET IDENTITY_INSERT [config].[FieldType] ON;

IF NOT EXISTS (SELECT 1 FROM [config].[FieldType] WHERE Id = 1)
INSERT INTO [config].[FieldType] (Id, Name) VALUES (1, 'date');

IF NOT EXISTS (SELECT 1 FROM [config].[FieldType] WHERE Id = 2)
INSERT INTO [config].[FieldType] (Id, Name) VALUES (2, 'varchar');

IF NOT EXISTS (SELECT 1 FROM [config].[FieldType] WHERE Id = 3)
INSERT INTO [config].[FieldType] (Id, Name) VALUES (3, 'int');  -- Changed from 'Int'

IF NOT EXISTS (SELECT 1 FROM [config].[FieldType] WHERE Id = 4)
INSERT INTO [config].[FieldType] (Id, Name) VALUES (4, 'bit');

-- Add decimal which is required by test
IF NOT EXISTS (SELECT 1 FROM [config].[FieldType] WHERE Id = 5)
INSERT INTO [config].[FieldType] (Id, Name) VALUES (5, 'decimal');

SET IDENTITY_INSERT [config].[FieldType] OFF;




-- Seed data for Language table
SET IDENTITY_INSERT [admin].[Language] ON;

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 1)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (1, 'English');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 2)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (2, 'Hindi');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 3)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (3, 'Spanish');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 4)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (4, 'French');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 5)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (5, 'German');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 6)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (6, 'Chinese');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 7)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (7, 'Japanese');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 8)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (8, 'Arabic');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 9)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (9, 'Portuguese');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 10)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (10, 'Russian');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 11)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (11, 'Dutch');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 12)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (12, 'Greek');

IF NOT EXISTS (SELECT 1 FROM [admin].[Language] WHERE ID = 13)
    INSERT INTO [admin].[Language] (ID, Name) VALUES (13, 'Turkish');

SET IDENTITY_INSERT [admin].[Language] OFF;





-- Seed data for PrimaryKeyType table
SET IDENTITY_INSERT [config].[PrimaryKeyType] ON;

IF NOT EXISTS (SELECT 1 FROM [config].[PrimaryKeyType] WHERE ID = 1)
INSERT INTO [config].[PrimaryKeyType] (ID, Name, Type, CreatedDate)
VALUES (1, 'Very Large Number', 'BIGINT', '2025-08-26T12:58:27.363');

IF NOT EXISTS (SELECT 1 FROM [config].[PrimaryKeyType] WHERE ID = 2)
INSERT INTO [config].[PrimaryKeyType] (ID, Name, Type, CreatedDate)
VALUES (2, 'Large Number', 'INT', '2025-08-26T12:58:27.363');

IF NOT EXISTS (SELECT 1 FROM [config].[PrimaryKeyType] WHERE ID = 3)
INSERT INTO [config].[PrimaryKeyType] (ID, Name, Type, CreatedDate)
VALUES (3, 'Small Number', 'SMALLINT', '2025-08-26T12:58:27.363');

IF NOT EXISTS (SELECT 1 FROM [config].[PrimaryKeyType] WHERE ID = 4)
INSERT INTO [config].[PrimaryKeyType] (ID, Name, Type, CreatedDate)
VALUES (4, 'Very Small Number', 'TINYINT', '2025-08-26T12:58:27.363');

IF NOT EXISTS (SELECT 1 FROM [config].[PrimaryKeyType] WHERE ID = 5)
INSERT INTO [config].[PrimaryKeyType] (ID, Name, Type, CreatedDate)
VALUES (5, 'Unique Identifier', 'UNIQUEIDENTIFIER', '2025-08-26T12:58:27.363');

SET IDENTITY_INSERT [config].[PrimaryKeyType] OFF;





-- Seed data for QueryType table
SET IDENTITY_INSERT [admin].[QueryType] ON;

IF NOT EXISTS (SELECT 1 FROM [admin].[QueryType] WHERE Id = 1)
INSERT INTO [admin].[QueryType] (Id, Name) VALUES (1, 'Reports');

IF NOT EXISTS (SELECT 1 FROM [admin].[QueryType] WHERE Id = 2)
INSERT INTO [admin].[QueryType] (Id, Name) VALUES (2, 'RuleBased');

IF NOT EXISTS (SELECT 1 FROM [admin].[QueryType] WHERE Id = 3)
INSERT INTO [admin].[QueryType] (Id, Name) VALUES (3, 'Matrix');

IF NOT EXISTS (SELECT 1 FROM [admin].[QueryType] WHERE Id = 4)
INSERT INTO [admin].[QueryType] (Id, Name) VALUES (4, 'Charts');

SET IDENTITY_INSERT [admin].[QueryType] OFF;





-- Seed data for UserToken table
IF NOT EXISTS (SELECT 1 FROM [admin].[UserToken] WHERE Id = 1)
BEGIN
    SET IDENTITY_INSERT [admin].[UserToken] ON;

    INSERT INTO [admin].[UserToken]
    (Id, UserId, Token, ExpiryDate, CreatedDate)
    VALUES
    (1, 1, 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9....',
     '2026-06-24T09:34:32.600', '2025-06-24T09:34:32.600');

    SET IDENTITY_INSERT [admin].[UserToken] OFF;
END





-- Seed data for ResourceType table
SET IDENTITY_INSERT [admin].[ResourceType] ON;

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 1)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (1, 'Warning', 'Warning-button', NULL, '2025-09-26T15:30:49.343', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 2)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (2, 'Menuitem', NULL, NULL, '2025-09-26T15:31:18.873', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 3)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (3, 'Tooltip', NULL, NULL, '2025-09-26T15:31:43.933', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 4)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (4, 'Button', NULL, NULL, '2025-09-26T15:32:17.990', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 5)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (5, 'Label', NULL, NULL, '2025-09-26T15:32:39.250', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 6)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (6, 'Dropdownitem', NULL, NULL, '2025-09-26T15:32:58.997', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 7)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (7, 'Action', NULL, NULL, '2025-09-26T15:33:13.993', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 8)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (8, 'Contextmenu', NULL, NULL, '2025-09-26T15:33:33.910', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 9)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (9, 'Menu', NULL, NULL, '2025-09-26T15:33:57.160', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ResourceType] WHERE ID = 10)
INSERT INTO [admin].[ResourceType] (ID, ResourceTypeName, Description, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate)
VALUES (10, 'Message', NULL, NULL, '2025-09-26T15:34:26.013', NULL, NULL);

SET IDENTITY_INSERT [admin].[ResourceType] OFF;





-- Seed data for ChartType table
SET IDENTITY_INSERT [admin].[ChartType] ON;

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 1)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (1, N'BoxPlot', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 2)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (2, N'Pyramid', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 3)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (3, N'Bubble', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 4)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (4, N'Scatter', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 5)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (5, N'Bullet', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 6)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (6, N'Funnel', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 7)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (7, N'Area', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 8)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (8, N'Donut', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 9)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (9, N'Line', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 10)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (10, N'Radar', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 11)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (11, N'Waterfall', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 12)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (12, N'Bar', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 13)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (13, N'Drilldowns', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 14)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (14, N'Polar', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 15)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (15, N'RangeBar', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 16)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (16, N'Stock', NULL, NULL, NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM [admin].[ChartType] WHERE Id = 17)
INSERT [admin].[ChartType] (Id, Name, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (17, N'Pie', NULL, NULL, NULL, NULL);

SET IDENTITY_INSERT [admin].[ChartType] OFF;





-- Seed data for ClientForm table (for FormPermission tests)

IF OBJECT_ID('[config].[ClientForm]') IS NOT NULL
BEGIN

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientForm] WHERE ID = 1)
    INSERT INTO [config].[ClientForm]
    (ID, Name, TableId, ClientId, ProjectId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate,
     DetailTableId, ParentId, ListProfileId, CardViewProfileId, SaveReuse, IsDocumentEnabled,
     SaveContinue, IsAddToList, IsBarcodePrinting, Delimiter, DisplayName, ListLabel,
     CardviewLabel, SearchProfileId)
    VALUES
    (1, 'TestForm', NULL, NULL, NULL, 1, GETDATE(), 1, GETDATE(),
     NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 'Test Form', 'Test Form List',
     'Test Form Card', NULL);

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientForm] WHERE ID = 2)
    INSERT INTO [config].[ClientForm]
    (ID, Name, TableId, ClientId, ProjectId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate,
     DetailTableId, ParentId, ListProfileId, CardViewProfileId, SaveReuse, IsDocumentEnabled,
     SaveContinue, IsAddToList, IsBarcodePrinting, Delimiter, DisplayName, ListLabel,
     CardviewLabel, SearchProfileId)
    VALUES
    (2, 'EditOnlyForm', NULL, NULL, NULL, 1, GETDATE(), 1, GETDATE(),
     NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 'Edit Only Form', 'Edit Only Form List',
     'Edit Only Form Card', NULL);

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientForm] WHERE ID = 3)
    INSERT INTO [config].[ClientForm]
    (ID, Name, TableId, ClientId, ProjectId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate,
     DetailTableId, ParentId, ListProfileId, CardViewProfileId, SaveReuse, IsDocumentEnabled,
     SaveContinue, IsAddToList, IsBarcodePrinting, Delimiter, DisplayName, ListLabel,
     CardviewLabel, SearchProfileId)
    VALUES
    (3, 'ViewOnlyForm', NULL, NULL, NULL, 1, GETDATE(), 1, GETDATE(),
     NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 'View Only Form', 'View Only Form List',
     'View Only Form Card', NULL);

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientForm] WHERE ID = 4)
    INSERT INTO [config].[ClientForm]
    (ID, Name, TableId, ClientId, ProjectId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate,
     DetailTableId, ParentId, ListProfileId, CardViewProfileId, SaveReuse, IsDocumentEnabled,
     SaveContinue, IsAddToList, IsBarcodePrinting, Delimiter, DisplayName, ListLabel,
     CardviewLabel, SearchProfileId)
    VALUES
    (4, 'AllPermissionsForm', NULL, NULL, NULL, 1, GETDATE(), 1, GETDATE(),
     NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 'All Permissions Form', 'All Permissions List',
     'All Permissions Card', NULL);

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientForm] WHERE ID = 5)
    INSERT INTO [config].[ClientForm]
    (ID, Name, TableId, ClientId, ProjectId, CreatedBy, CreatedDate, ModifiedBy, ModifiedDate,
     DetailTableId, ParentId, ListProfileId, CardViewProfileId, SaveReuse, IsDocumentEnabled,
     SaveContinue, IsAddToList, IsBarcodePrinting, Delimiter, DisplayName, ListLabel,
     CardviewLabel, SearchProfileId)
    VALUES
    (5, 'ParentForm', NULL, NULL, NULL, 1, GETDATE(), 1, GETDATE(),
     NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 'Parent Form', 'Parent Form List',
     'Parent Form Card', NULL);

END



-- Seed data for Master ClientMenu
IF OBJECT_ID('[config].[ClientMenu]') IS NOT NULL
BEGIN
    DECLARE @MasterId INT;
    SELECT @MasterId = ID FROM [config].[ClientMenu] WHERE Name = 'Master' AND ParentID IS NULL AND ISNULL(IsClientMenu, 0) = 1;
    IF @MasterId IS NULL
    BEGIN
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Master', NULL, NULL, 'fa-solid fa-layer-group', NULL, 1, 1000, 'System', GETUTCDATE());
        SET @MasterId = SCOPE_IDENTITY();
    END

    -- Manage Permissions
    DECLARE @ManagePermId INT;
    SELECT @ManagePermId = ID FROM [config].[ClientMenu] WHERE Name = 'Manage Permissions' AND ParentID = @MasterId;
    IF @ManagePermId IS NULL
    BEGIN
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Manage Permissions', @MasterId, NULL, '/Icon/manage_permission.svg', '/Icon/manage_permission.svg', 1, 1, 'System', GETUTCDATE());
        SET @ManagePermId = SCOPE_IDENTITY();
    END

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Role' AND ParentID = @ManagePermId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Role', @ManagePermId, '/Role/RoleList', '/Icon/users-gear-solid.svg', '/Icon/users-gear-solid.svg', 1, 1, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Users' AND ParentID = @ManagePermId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Users', @ManagePermId, '/AppUser/AppUserList', '/Icon/user-regular.svg', '/Icon/user-regular.svg', 1, 2, 'System', GETUTCDATE());

    -- Direct items under Master
    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Email Logs' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Email Logs', @MasterId, '/EmailLogs/EmailLogsList', '/Icon/EmailLogs.png', '/Icon/EmailLogs.png', 1, 2, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Notification' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Notification', @MasterId, '/Notification/NotificationList', '/Icon/bell-regular.svg', '/Icon/bell-regular.svg', 1, 3, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Link' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Link', @MasterId, '/Link/LinkList', '/Icon/link-solid.svg', '/Icon/link-solid.svg', 1, 4, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Document' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Document', @MasterId, '/Document/DocumentList', '/Icon/paperclip-solid.svg', '/Icon/paperclip-solid.svg', 1, 5, 'System', GETUTCDATE());

    -- Manage Report
    DECLARE @ManageReportId INT;
    SELECT @ManageReportId = ID FROM [config].[ClientMenu] WHERE Name = 'Manage Report' AND ParentID = @MasterId;
    IF @ManageReportId IS NULL
    BEGIN
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Manage Report', @MasterId, NULL, '/Icon/report.svg', '/Icon/report.svg', 1, 6, 'System', GETUTCDATE());
        SET @ManageReportId = SCOPE_IDENTITY();
    END

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Report' AND ParentID = @ManageReportId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Report', @ManageReportId, '/Report/ReportList', '/Icon/report.svg', '/Icon/report.svg', 1, 1, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Report Category' AND ParentID = @ManageReportId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Report Category', @ManageReportId, '/ReportCategory/ReportCategoryList', '/Icon/report-file.svg', '/Icon/report-file.svg', 1, 2, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Excel Report Configuration' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Excel Report Configuration', @MasterId, '/ExcelReportConfig/ExcelReportConfigList', '/Icon/excel-report.png', '/Icon/excel-report.png', 1, 7, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'App Setting' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('App Setting', @MasterId, '/AppSetting/AppSettingList', '/Icon/gear-solid.svg', '/Icon/gear-solid.svg', 1, 8, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Password Policy' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Password Policy', @MasterId, '/PasswordPolicy/PasswordPolicyList', '/Icon/user-lock-solid.svg', '/Icon/user-lock-solid.svg', 1, 9, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Email Template' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Email Template', @MasterId, '/EmailTemplate/EmailTemplateList', '/Icon/excel-report.png', '/Icon/excel-report.png', 1, 10, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Kpi' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Kpi', @MasterId, '/Kpi/KpiList', '/Icon/icons8-benchmark-50.png', '/Icon/icons8-benchmark-50.png', 1, 11, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Chart Configuration' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Chart Configuration', @MasterId, '/Chart/ChartList', '/Icon/free-chart-icon-646-thumb.png', '/Icon/free-chart-icon-646-thumb.png', 1, 12, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Dashboard Profile' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Dashboard Profile', @MasterId, '/DashboardProfile/DashboardProfileList', '/Icon/free-chart-icon-646-thumb.png', '/Icon/free-chart-icon-646-thumb.png', 1, 13, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Predefined Query' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Predefined Query', @MasterId, '/PredefinedQuery/PredefinedQuerylist', '/Icon/data-searching.png', '/Icon/data-searching.png', 1, 14, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Resource String' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Resource String', @MasterId, '/ResourceString/ResourceStringList', '/Icon/resourcestring.png', '/Icon/resourcestring.png', 1, 15, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Sequence Format' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Sequence Format', @MasterId, '/SequenceFormat/SequenceFormatList', '/Icon/sequence-format.png', '/Icon/sequence-format.png', 1, 16, 'System', GETUTCDATE());

    -- Integration Framework
    DECLARE @IntFrameworkId INT;
    SELECT @IntFrameworkId = ID FROM [config].[ClientMenu] WHERE Name = 'Integration Framework' AND ParentID = @MasterId;
    IF @IntFrameworkId IS NULL
    BEGIN
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Integration Framework', @MasterId, NULL, '/Icon/Integration.svg', '/Icon/Integration.svg', 1, 17, 'System', GETUTCDATE());
        SET @IntFrameworkId = SCOPE_IDENTITY();
    END

    DECLARE @FileIntId INT;
    SELECT @FileIntId = ID FROM [config].[ClientMenu] WHERE Name = 'File Integration' AND ParentID = @IntFrameworkId;
    IF @FileIntId IS NULL
    BEGIN
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('File Integration', @IntFrameworkId, NULL, '/Icon/fileIntegration.svg', '/Icon/fileIntegration.svg', 1, 1, 'System', GETUTCDATE());
        SET @FileIntId = SCOPE_IDENTITY();
    END

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Inbound' AND ParentID = @FileIntId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Inbound', @FileIntId, '/FileIntegration/HeaderConfigurationList?direction=inbound', '/Icon/settings.svg', '/Icon/settings.svg', 1, 1, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Outbound' AND ParentID = @FileIntId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Outbound', @FileIntId, '/FileIntegration/HeaderConfigurationList?direction=outbound', '/Icon/settings.svg', '/Icon/settings.svg', 1, 2, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Rest Pull API Integration' AND ParentID = @IntFrameworkId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Rest Pull API Integration', @IntFrameworkId, '/RestPullIntegration/HeaderConfigurationList', '/Icon/restpull.svg', '/Icon/restpull.svg', 1, 2, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Rest Push API Integration' AND ParentID = @IntFrameworkId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Rest Push API Integration', @IntFrameworkId, '/RestPushIntegration/HeaderConfigurationList', '/Icon/restpush.svg', '/Icon/restpush.svg', 1, 3, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'XML Integration' AND ParentID = @IntFrameworkId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('XML Integration', @IntFrameworkId, '/XmlIntegrations/xmlIntegrationList', '/Icon/xml.svg', '/Icon/xml.svg', 1, 4, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Pdf Report Configuration' AND ParentID = @MasterId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Pdf Report Configuration', @MasterId, '/PdfReportConfiguration/PdfReportConfigurationList', '/Icon/PdfReport.png', '/Icon/PdfReport.png', 1, 18, 'System', GETUTCDATE());

    -- SSO
    DECLARE @SsoId INT;
    SELECT @SsoId = ID FROM [config].[ClientMenu] WHERE Name = 'SSO' AND ParentID = @MasterId;
    IF @SsoId IS NULL
    BEGIN
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('SSO', @MasterId, NULL, '/Icon/manage_permission.svg', '/Icon/manage_permission.svg', 1, 19, 'System', GETUTCDATE());
        SET @SsoId = SCOPE_IDENTITY();
    END

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Configuration' AND ParentID = @SsoId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Configuration', @SsoId, '/SSOConfiguration/SSOConfigurationList', '/Icon/users-gear-solid.svg', '/Icon/users-gear-solid.svg', 1, 1, 'System', GETUTCDATE());

    IF NOT EXISTS (SELECT 1 FROM [config].[ClientMenu] WHERE Name = 'Setting' AND ParentID = @SsoId)
        INSERT INTO [config].[ClientMenu] (Name, ParentID, FormPath, MenuIcon, IconPath, IsClientMenu, InOrder, CreatedBy, CreatedDate)
        VALUES ('Setting', @SsoId, '/SSOSettings/SSOSettingsList', '/Icon/user-regular.svg', '/Icon/user-regular.svg', 1, 2, 'System', GETUTCDATE());
END
