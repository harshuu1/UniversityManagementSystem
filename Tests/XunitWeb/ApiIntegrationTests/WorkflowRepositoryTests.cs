using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Dapper;
using Entities.Models.Auth;
using Entities.Models.Workflow;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Repositories;
using Xunit;
using DBContext = DapperDB.DapperDbContext.DbContext;

namespace XunitWeb.ApiIntegrationTests
{
    public class WorkflowRepositoryTests : IAsyncLifetime
    {
        private readonly string _testDbName = $"WorkflowTest_{Guid.NewGuid():N}";
        private string _connStr = string.Empty;
        private DBContext _dbContext = null!;

        private const int MakerUserId = 101;
        private const int SupervisorUserId = 102;
        private const int PlantHeadUserId = 103;

        private int _headerId;
        private int _draftStageId;
        private int _supStageId;
        private int _plantHeadStageId;
        private int _lockedStageId;
        private int _rejectedStageId;

        private int _transSubmitId;
        private int _transSupApproveId;
        private int _transSupSendBackId;
        private int _transPlantApproveId;

        public async Task InitializeAsync()
        {
            string masterConn = "Data Source=(localdb)\\MSSQLLocalDB;Database=master;trusted_connection=true;TrustServerCertificate=True";
            _connStr = $"Data Source=(localdb)\\MSSQLLocalDB;Database={_testDbName};trusted_connection=true;TrustServerCertificate=True";

            using (var master = new SqlConnection(masterConn))
            {
                await master.OpenAsync();
                await master.ExecuteAsync($"CREATE DATABASE [{_testDbName}];");
            }

            var cfg = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { { "ConnectionStrings:connection", _connStr } })
                .Build();
            _dbContext = new DBContext(cfg);

            using var conn = _dbContext.CreateConnection();
            await conn.ExecuteAsync(@"
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'admin') EXEC('CREATE SCHEMA admin');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'config') EXEC('CREATE SCHEMA config');

CREATE TABLE [config].[TableDefination] (ID INT PRIMARY KEY, Name NVARCHAR(150));
INSERT INTO [config].[TableDefination] (ID, Name) VALUES (1, 'PurchaseOrder');

CREATE TABLE [admin].[Role] (ID INT PRIMARY KEY, Name NVARCHAR(100), IsAdministrator BIT DEFAULT 0);
INSERT INTO [admin].[Role] (ID, Name, IsAdministrator) VALUES
(1, 'Maker', 0),
(2, 'Supervisor', 0),
(3, 'Plant Head', 0),
(4, 'SuperAdmin', 1);

CREATE TABLE [admin].[AppUser] (ID INT PRIMARY KEY, FirstName NVARCHAR(100), LastName NVARCHAR(100), Email NVARCHAR(150), RoleId INT);
INSERT INTO [admin].[AppUser] (ID, FirstName, LastName, Email, RoleId) VALUES
(101, 'Alice', 'Maker', 'alice@test.local', 1),
(102, 'Bob', 'Supervisor', 'bob@test.local', 2),
(103, 'Carol', 'PlantHead', 'carol@test.local', 3);
");

            var bootstrapRepo = CreateRepo(MakerUserId, 1, "Alice", "Maker", "alice@test.local");
            await bootstrapRepo.EnsureWorkflowSchemaAsync();

            _headerId = 10;
            _draftStageId = 1001;
            _supStageId = 1002;
            _plantHeadStageId = 1003;
            _lockedStageId = 1004;
            _rejectedStageId = 1005;

            _transSubmitId = 2001;
            _transSupApproveId = 2002;
            _transSupSendBackId = 2003;
            _transPlantApproveId = 2004;

            await conn.ExecuteAsync(@"
INSERT INTO [admin].[WorkflowHeader] (Id, FormId, TableId, FormName, TableName, Name, IsActive, EnforceMakerChecker)
VALUES (@HeaderId, 55, 1, 'POForm', 'PurchaseOrder', 'PO 4-Tier Approval', 1, 1);

INSERT INTO [admin].[WorkflowStage] (Id, WorkflowHeaderId, StageName, StageOrder, RoleName, IsInitialStage, IsFinalLockStage, BadgeColor) VALUES
(@DraftId, @HeaderId, 'Draft', 1, 'Maker', 1, 0, 'secondary'),
(@SupId, @HeaderId, 'Supervisor Review', 2, 'Supervisor', 0, 0, 'warning'),
(@PlantId, @HeaderId, 'Plant Head Signoff', 3, 'Plant Head', 0, 0, 'info'),
(@LockedId, @HeaderId, 'Approved & Locked', 4, 'Admin', 0, 1, 'success'),
(@RejId, @HeaderId, 'Rejected', 5, 'Supervisor', 0, 0, 'danger');

INSERT INTO [admin].[WorkflowTransition] (Id, WorkflowHeaderId, FromStageId, ToStageId, ActionName, ButtonLabel, ButtonColor, RequiresComments) VALUES
(@TSubmit, @HeaderId, @DraftId, @SupId, 'Submit', 'Submit for Review', 'primary', 0),
(@TSupApp, @HeaderId, @SupId, @PlantId, 'Approve', 'Verify & Advance', 'success', 1),
(@TSupBack, @HeaderId, @SupId, @DraftId, 'Send Back', 'Send Back to Maker', 'warning', 1),
(@TPlantApp, @HeaderId, @PlantId, @LockedId, 'Approve', 'Final Signoff & Lock', 'success', 1);
", new
            {
                HeaderId = _headerId,
                DraftId = _draftStageId,
                SupId = _supStageId,
                PlantId = _plantHeadStageId,
                LockedId = _lockedStageId,
                RejId = _rejectedStageId,
                TSubmit = _transSubmitId,
                TSupApp = _transSupApproveId,
                TSupBack = _transSupSendBackId,
                TPlantApp = _transPlantApproveId
            });
        }

        public async Task DisposeAsync()
        {
            SqlConnection.ClearAllPools();
            string masterConn = "Data Source=(localdb)\\MSSQLLocalDB;Database=master;trusted_connection=true;TrustServerCertificate=True";
            using var master = new SqlConnection(masterConn);
            await master.OpenAsync();
            await master.ExecuteAsync($@"
IF DB_ID('{_testDbName}') IS NOT NULL
BEGIN
    ALTER DATABASE [{_testDbName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [{_testDbName}];
END");
        }

        private WorkflowRepository CreateRepo(int userId, int roleId, string firstName, string lastName, string email)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim("roleId", roleId.ToString()),
                new Claim("firstName", firstName),
                new Claim("lastName", lastName),
                new Claim("email", email)
            }, "Test");

            var accessor = new HttpContextAccessor
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };

            return new WorkflowRepository(_dbContext, new UserInfo(accessor));
        }

        [Fact]
        public async Task Full_MultiTier_MakerChecker_Lifecycle_Enforces_Roles_Comments_And_Locks()
        {
            const int formId = 55;
            const string tableName = "PurchaseOrder";
            const string recordId = "500";

            var makerRepo = CreateRepo(MakerUserId, 1, "Alice", "Maker", "alice@test.local");
            var supervisorRepo = CreateRepo(SupervisorUserId, 2, "Bob", "Supervisor", "bob@test.local");
            var plantHeadRepo = CreateRepo(PlantHeadUserId, 3, "Carol", "PlantHead", "carol@test.local");

            // 1. Initialize in Draft
            await makerRepo.InitializeWorkflowIfEnabledAsync(formId, tableName, recordId, MakerUserId);
            var st1 = await makerRepo.GetRecordStatusAsync(formId, tableName, recordId);
            Assert.True(st1.IsWorkflowEnabled);
            Assert.Equal("Draft", st1.CurrentStageName);
            Assert.True(st1.IsRecordEditable);
            Assert.False(st1.IsLocked);
            await makerRepo.EnsureRecordEditableAsync(tableName, recordId);

            // 2. Maker submits Draft -> Supervisor Review
            var submitRes = await makerRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId,
                TableName = tableName,
                RecordId = recordId,
                TransitionId = _transSubmitId,
                Comments = "Ready for review"
            });
            Assert.True(submitRes.Success);
            Assert.Equal("Supervisor Review", submitRes.Status!.CurrentStageName);
            Assert.False(submitRes.Status.IsRecordEditable);

            // 3. Direct edit/delete is blocked while in Supervisor Review
            await Assert.ThrowsAsync<InvalidOperationException>(() => makerRepo.EnsureRecordEditableAsync(tableName, recordId));
            await Assert.ThrowsAsync<InvalidOperationException>(() => makerRepo.EnsureRecordDeletableAsync(tableName, recordId));

            // 4. Maker cannot approve their own record (role + Maker-Checker)
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => makerRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId,
                TableName = tableName,
                RecordId = recordId,
                TransitionId = _transSupApproveId,
                Comments = "Self-approve attempt"
            }));

            // 5. Wrong role (Plant Head) cannot approve Supervisor Review
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => plantHeadRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId,
                TableName = tableName,
                RecordId = recordId,
                TransitionId = _transSupApproveId,
                Comments = "Wrong tier"
            }));

            // 6. Supervisor missing required comments -> ValidationException
            await Assert.ThrowsAsync<ValidationException>(() => supervisorRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId,
                TableName = tableName,
                RecordId = recordId,
                TransitionId = _transSupApproveId,
                Comments = "   "
            }));

            // 7. Supervisor sends back to Draft -> unlocks record
            var sendBackRes = await supervisorRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId,
                TableName = tableName,
                RecordId = recordId,
                TransitionId = _transSupSendBackId,
                Comments = "Fix tax amount"
            });
            Assert.Equal("Draft", sendBackRes.Status!.CurrentStageName);
            Assert.True(sendBackRes.Status.IsRecordEditable);
            await makerRepo.EnsureRecordEditableAsync(tableName, recordId);

            // 8. Maker re-submits -> Supervisor approves -> Plant Head final signoff & lock
            await makerRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId, TableName = tableName, RecordId = recordId, TransitionId = _transSubmitId
            });
            await supervisorRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId, TableName = tableName, RecordId = recordId, TransitionId = _transSupApproveId, Comments = "Verified"
            });
            var finalRes = await plantHeadRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId, TableName = tableName, RecordId = recordId, TransitionId = _transPlantApproveId, Comments = "Approved & Locked"
            });

            Assert.Equal("Approved & Locked", finalRes.Status!.CurrentStageName);
            Assert.True(finalRes.Status.IsLocked);
            Assert.False(finalRes.Status.IsRecordEditable);
            Assert.False(finalRes.Status.IsRecordDeletable);
            Assert.Equal(6, finalRes.Status.History.Count); // Created + 5 transitions

            // 9. Locked record permanently blocks edits, deletes, and transitions
            await Assert.ThrowsAsync<InvalidOperationException>(() => plantHeadRepo.EnsureRecordEditableAsync(tableName, recordId));
            await Assert.ThrowsAsync<InvalidOperationException>(() => plantHeadRepo.EnsureRecordDeletableAsync(tableName, recordId));
            await Assert.ThrowsAsync<InvalidOperationException>(() => plantHeadRepo.ExecuteTransitionAsync(new ExecuteWorkflowTransitionRequest
            {
                FormId = formId, TableName = tableName, RecordId = recordId, TransitionId = _transPlantApproveId, Comments = "Retry"
            }));

            // 10. Batch status check
            var batch = await makerRepo.GetBatchStatusesAsync(formId, tableName, new List<string> { recordId, "999" });
            Assert.True(batch.ContainsKey(recordId));
            Assert.True(batch[recordId].IsLocked);
            Assert.Equal("Approved & Locked", batch[recordId].CurrentStageName);
            Assert.Equal("Draft", batch["999"].CurrentStageName);
        }
    }
}
