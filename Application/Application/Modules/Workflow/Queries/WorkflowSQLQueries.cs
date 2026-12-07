using Entities.Enums;

namespace Application.Modules.Workflow.Queries
{
    public static class WorkflowSQLQueries
    {
        private static string AdminSchema => DatabaseSchema.Admin.ToSchemaName();
        private static string ConfigSchema => DatabaseSchema.Config.ToSchemaName();

        public static string EnsureSchemaSql => $@"
IF OBJECT_ID('[{AdminSchema}].[WorkflowHeader]', 'U') IS NULL
BEGIN
    CREATE TABLE [{AdminSchema}].[WorkflowHeader] (
        [Id] INT NOT NULL PRIMARY KEY,
        [FormId] INT NOT NULL,
        [TableId] INT NOT NULL,
        [FormName] NVARCHAR(150) NULL,
        [TableName] NVARCHAR(150) NULL,
        [Name] NVARCHAR(100) NOT NULL,
        [Description] NVARCHAR(500) NULL,
        [IsActive] BIT NOT NULL DEFAULT 1,
        [EnforceMakerChecker] BIT NOT NULL DEFAULT 1,
        [CreatedBy] INT NULL,
        [CreatedDate] DATETIME NULL,
        [ModifiedBy] INT NULL,
        [ModifiedDate] DATETIME NULL
    );
END

IF OBJECT_ID('[{AdminSchema}].[WorkflowStage]', 'U') IS NULL
BEGIN
    CREATE TABLE [{AdminSchema}].[WorkflowStage] (
        [Id] INT NOT NULL PRIMARY KEY,
        [WorkflowHeaderId] INT NOT NULL,
        [StageName] NVARCHAR(100) NOT NULL,
        [StageOrder] INT NOT NULL,
        [RoleId] INT NULL,
        [RoleName] NVARCHAR(100) NULL,
        [IsInitialStage] BIT NOT NULL DEFAULT 0,
        [IsFinalLockStage] BIT NOT NULL DEFAULT 0,
        [BadgeColor] NVARCHAR(30) NULL DEFAULT 'secondary'
    );
END

IF OBJECT_ID('[{AdminSchema}].[WorkflowTransition]', 'U') IS NULL
BEGIN
    CREATE TABLE [{AdminSchema}].[WorkflowTransition] (
        [Id] INT NOT NULL PRIMARY KEY,
        [WorkflowHeaderId] INT NOT NULL,
        [FromStageId] INT NOT NULL,
        [ToStageId] INT NOT NULL,
        [ActionName] NVARCHAR(50) NOT NULL,
        [ButtonLabel] NVARCHAR(50) NOT NULL,
        [ButtonColor] NVARCHAR(30) NULL DEFAULT 'primary',
        [RequiresComments] BIT NOT NULL DEFAULT 1
    );
END

IF OBJECT_ID('[{AdminSchema}].[WorkflowInstance]', 'U') IS NULL
BEGIN
    CREATE TABLE [{AdminSchema}].[WorkflowInstance] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [WorkflowHeaderId] INT NOT NULL,
        [FormId] INT NOT NULL,
        [TableName] NVARCHAR(128) NOT NULL,
        [RecordId] NVARCHAR(100) NOT NULL,
        [CurrentStageId] INT NOT NULL,
        [CurrentStageName] NVARCHAR(100) NOT NULL,
        [BadgeColor] NVARCHAR(30) NULL DEFAULT 'secondary',
        [IsLocked] BIT NOT NULL DEFAULT 0,
        [IsInitialStage] BIT NOT NULL DEFAULT 1,
        [MakerUserId] INT NULL,
        [CurrentAssigneeRole] NVARCHAR(100) NULL,
        [CreatedBy] INT NULL,
        [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedBy] INT NULL,
        [ModifiedDate] DATETIME NULL
    );
    CREATE INDEX IX_WorkflowInstance_Table_Record ON [{AdminSchema}].[WorkflowInstance]([TableName], [RecordId]);
END

IF OBJECT_ID('[{AdminSchema}].[WorkflowHistory]', 'U') IS NULL
BEGIN
    CREATE TABLE [{AdminSchema}].[WorkflowHistory] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [WorkflowInstanceId] INT NOT NULL,
        [WorkflowHeaderId] INT NOT NULL,
        [TableName] NVARCHAR(128) NOT NULL,
        [RecordId] NVARCHAR(100) NOT NULL,
        [FromStageId] INT NULL,
        [FromStageName] NVARCHAR(100) NULL,
        [ToStageId] INT NOT NULL,
        [ToStageName] NVARCHAR(100) NOT NULL,
        [ActionName] NVARCHAR(50) NOT NULL,
        [Comments] NVARCHAR(MAX) NULL,
        [ActionByUserId] INT NULL,
        [ActionByUserName] NVARCHAR(200) NULL,
        [ActionByRoleName] NVARCHAR(100) NULL,
        [ActionDate] DATETIME NOT NULL DEFAULT GETUTCDATE()
    );
    CREATE INDEX IX_WorkflowHistory_Instance ON [{AdminSchema}].[WorkflowHistory]([WorkflowInstanceId]);
END";

        public static string GetHeaderByFormId => $@"
            SELECT TOP 1 Id, FormId, TableId, FormName, TableName, Name, Description, IsActive, EnforceMakerChecker
            FROM [{AdminSchema}].[WorkflowHeader]
            WHERE FormId = @FormId AND IsActive = 1;";

        public static string GetHeaderByTableName => $@"
            SELECT TOP 1 WH.Id, WH.FormId, WH.TableId, WH.FormName, WH.TableName, WH.Name, WH.Description, WH.IsActive, WH.EnforceMakerChecker
            FROM [{AdminSchema}].[WorkflowHeader] WH
            LEFT JOIN [{ConfigSchema}].[TableDefination] TD ON WH.TableId = TD.ID
            WHERE (LOWER(WH.TableName) = LOWER(@TableName) OR LOWER(TD.Name) = LOWER(@TableName))
              AND WH.IsActive = 1;";

        public static string GetStagesByHeaderId => $@"
            SELECT Id, WorkflowHeaderId, StageName, StageOrder, RoleId, RoleName, IsInitialStage, IsFinalLockStage, BadgeColor
            FROM [{AdminSchema}].[WorkflowStage]
            WHERE WorkflowHeaderId = @WorkflowHeaderId
            ORDER BY StageOrder ASC;";

        public static string GetTransitionsByHeaderId => $@"
            SELECT WT.Id, WT.WorkflowHeaderId, WT.FromStageId, WT.ToStageId, WT.ActionName, WT.ButtonLabel, WT.ButtonColor, WT.RequiresComments,
                   FS.StageName AS FromStageName, TS.StageName AS ToStageName
            FROM [{AdminSchema}].[WorkflowTransition] WT
            LEFT JOIN [{AdminSchema}].[WorkflowStage] FS ON WT.FromStageId = FS.Id
            LEFT JOIN [{AdminSchema}].[WorkflowStage] TS ON WT.ToStageId = TS.Id
            WHERE WT.WorkflowHeaderId = @WorkflowHeaderId;";

        public static string GetInstanceByTableAndRecord => $@"
            SELECT TOP 1 *
            FROM [{AdminSchema}].[WorkflowInstance]
            WHERE LOWER(TableName) = LOWER(@TableName) AND RecordId = @RecordId;";

        public static string GetInstancesBatch => $@"
            SELECT RecordId, CurrentStageName, BadgeColor, IsLocked, IsInitialStage, CurrentAssigneeRole
            FROM [{AdminSchema}].[WorkflowInstance]
            WHERE LOWER(TableName) = LOWER(@TableName) AND RecordId IN @RecordIds;";

        public static string InsertInstance => $@"
            INSERT INTO [{AdminSchema}].[WorkflowInstance]
                (WorkflowHeaderId, FormId, TableName, RecordId, CurrentStageId, CurrentStageName, BadgeColor, IsLocked, IsInitialStage, MakerUserId, CurrentAssigneeRole, CreatedBy, CreatedDate)
            VALUES
                (@WorkflowHeaderId, @FormId, @TableName, @RecordId, @CurrentStageId, @CurrentStageName, @BadgeColor, @IsLocked, @IsInitialStage, @MakerUserId, @CurrentAssigneeRole, @CreatedBy, GETUTCDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        public static string UpdateInstance => $@"
            UPDATE [{AdminSchema}].[WorkflowInstance]
            SET CurrentStageId = @CurrentStageId,
                CurrentStageName = @CurrentStageName,
                BadgeColor = @BadgeColor,
                IsLocked = @IsLocked,
                IsInitialStage = @IsInitialStage,
                CurrentAssigneeRole = @CurrentAssigneeRole,
                MakerUserId = COALESCE(MakerUserId, @MakerUserId),
                ModifiedBy = @ModifiedBy,
                ModifiedDate = GETUTCDATE()
            WHERE Id = @Id;";

        public static string InsertHistory => $@"
            INSERT INTO [{AdminSchema}].[WorkflowHistory]
                (WorkflowInstanceId, WorkflowHeaderId, TableName, RecordId, FromStageId, FromStageName, ToStageId, ToStageName, ActionName, Comments, ActionByUserId, ActionByUserName, ActionByRoleName, ActionDate)
            VALUES
                (@WorkflowInstanceId, @WorkflowHeaderId, @TableName, @RecordId, @FromStageId, @FromStageName, @ToStageId, @ToStageName, @ActionName, @Comments, @ActionByUserId, @ActionByUserName, @ActionByRoleName, GETUTCDATE());";

        public static string GetHistoryByTableAndRecord => $@"
            SELECT *
            FROM [{AdminSchema}].[WorkflowHistory]
            WHERE LOWER(TableName) = LOWER(@TableName) AND RecordId = @RecordId
            ORDER BY ActionDate DESC, Id DESC;";

        public static string DeleteInstanceAndHistory => $@"
            DELETE FROM [{AdminSchema}].[WorkflowHistory]
            WHERE LOWER(TableName) = LOWER(@TableName) AND RecordId = @RecordId;
            DELETE FROM [{AdminSchema}].[WorkflowInstance]
            WHERE LOWER(TableName) = LOWER(@TableName) AND RecordId = @RecordId;";

        public static string GetUserRoleInfo => $@"
            SELECT TOP 1
                U.ID AS UserId,
                LTRIM(RTRIM(ISNULL(U.FirstName, '') + ' ' + ISNULL(U.LastName, ''))) AS FullName,
                U.Email,
                U.RoleId,
                R.Name AS RoleName,
                ISNULL(R.IsAdministrator, 0) AS IsAdministrator
            FROM [{AdminSchema}].[AppUser] U
            LEFT JOIN [{AdminSchema}].[Role] R ON U.RoleId = R.ID
            WHERE U.ID = @UserId;";

        public static string GetRoleById => $@"
            SELECT TOP 1 ID, Name, ISNULL(IsAdministrator, 0) AS IsAdministrator
            FROM [{AdminSchema}].[Role]
            WHERE ID = @RoleId;";

        public static string GetActiveNonLockedInstances => $@"
            SELECT WI.*
            FROM [{AdminSchema}].[WorkflowInstance] WI
            INNER JOIN [{AdminSchema}].[WorkflowHeader] WH ON WI.WorkflowHeaderId = WH.Id
            WHERE WH.IsActive = 1 AND WI.IsLocked = 0 AND WI.IsInitialStage = 0
            ORDER BY WI.CreatedDate DESC;";
    }
}
