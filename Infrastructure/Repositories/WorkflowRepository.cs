using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Application.Modules.Workflow.Queries;
using Dapper;
using Entities.Models.Auth;
using Entities.Models.Workflow;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class WorkflowRepository(DbContext context, IUserInfo userInfo) : IWorkflow
    {
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;
        private static readonly ConcurrentDictionary<string, bool> _schemaReady = new(StringComparer.OrdinalIgnoreCase);

        private sealed class CurrentUserRoleInfo
        {
            public int UserId { get; set; }
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public int? RoleId { get; set; }
            public string? RoleName { get; set; }
            public bool IsAdministrator { get; set; }
        }

        public async Task EnsureWorkflowSchemaAsync()
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);
        }

        private static async Task EnsureSchemaInternalAsync(IDbConnection connection)
        {
            var key = connection.ConnectionString ?? string.Empty;
            if (_schemaReady.ContainsKey(key))
                return;

            await connection.ExecuteAsync(WorkflowSQLQueries.EnsureSchemaSql);
            _schemaReady.TryAdd(key, true);
        }

        public async Task<WorkflowHeaderModel?> GetWorkflowByFormOrTableAsync(int formId, string? tableName = null)
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            WorkflowHeaderModel? header = null;
            if (formId > 0)
            {
                header = await connection.QueryFirstOrDefaultAsync<WorkflowHeaderModel>(
                    WorkflowSQLQueries.GetHeaderByFormId, new { FormId = formId });
            }

            if (header == null && !string.IsNullOrWhiteSpace(tableName))
            {
                header = await connection.QueryFirstOrDefaultAsync<WorkflowHeaderModel>(
                    WorkflowSQLQueries.GetHeaderByTableName, new { TableName = tableName.Trim() });
            }

            if (header == null)
                return null;

            header.Stages = (await connection.QueryAsync<WorkflowStageModel>(
                WorkflowSQLQueries.GetStagesByHeaderId, new { WorkflowHeaderId = header.Id })).ToList();

            header.Transitions = (await connection.QueryAsync<WorkflowTransitionModel>(
                WorkflowSQLQueries.GetTransitionsByHeaderId, new { WorkflowHeaderId = header.Id })).ToList();

            return header;
        }

        public async Task InitializeWorkflowIfEnabledAsync(int formId, string tableName, string recordId, int? makerUserId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            var header = await GetWorkflowByFormOrTableAsync(formId, tableName);
            if (header == null || !header.IsActive || header.Stages.Count == 0)
                return;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var existing = await connection.QueryFirstOrDefaultAsync<WorkflowInstanceModel>(
                WorkflowSQLQueries.GetInstanceByTableAndRecord,
                new { TableName = tableName, RecordId = recordId });

            if (existing != null)
                return;

            var initialStage = header.Stages.FirstOrDefault(s => s.IsInitialStage)
                               ?? header.Stages.OrderBy(s => s.StageOrder).First();

            int? effectiveUserId = makerUserId ?? _userInfo.UserId;
            var userRole = await GetCurrentUserRoleInfoAsync(connection, effectiveUserId);

            int instanceId = await connection.ExecuteScalarAsync<int>(WorkflowSQLQueries.InsertInstance, new
            {
                WorkflowHeaderId = header.Id,
                FormId = header.FormId,
                TableName = tableName,
                RecordId = recordId,
                CurrentStageId = initialStage.Id,
                CurrentStageName = initialStage.StageName,
                BadgeColor = string.IsNullOrWhiteSpace(initialStage.BadgeColor) ? "secondary" : initialStage.BadgeColor,
                IsLocked = initialStage.IsFinalLockStage,
                IsInitialStage = initialStage.IsInitialStage,
                MakerUserId = effectiveUserId,
                CurrentAssigneeRole = initialStage.RoleName,
                CreatedBy = effectiveUserId
            });

            await connection.ExecuteAsync(WorkflowSQLQueries.InsertHistory, new
            {
                WorkflowInstanceId = instanceId,
                WorkflowHeaderId = header.Id,
                TableName = tableName,
                RecordId = recordId,
                FromStageId = (int?)null,
                FromStageName = (string?)null,
                ToStageId = initialStage.Id,
                ToStageName = initialStage.StageName,
                ActionName = "Created",
                Comments = "Record initialized in workflow",
                ActionByUserId = effectiveUserId,
                ActionByUserName = userRole?.FullName ?? _userInfo.Email ?? "System",
                ActionByRoleName = userRole?.RoleName ?? initialStage.RoleName
            });
        }

        public async Task<WorkflowRecordStatusDto> GetRecordStatusAsync(int formId, string tableName, string recordId)
        {
            var header = await GetWorkflowByFormOrTableAsync(formId, tableName);
            if (header == null || !header.IsActive || header.Stages.Count == 0)
            {
                return new WorkflowRecordStatusDto
                {
                    IsWorkflowEnabled = false,
                    FormId = formId,
                    TableName = tableName ?? string.Empty,
                    RecordId = recordId ?? string.Empty,
                    IsRecordEditable = true,
                    IsRecordDeletable = true
                };
            }

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var instance = !string.IsNullOrWhiteSpace(recordId)
                ? await connection.QueryFirstOrDefaultAsync<WorkflowInstanceModel>(
                    WorkflowSQLQueries.GetInstanceByTableAndRecord,
                    new { TableName = tableName, RecordId = recordId })
                : null;

            WorkflowStageModel currentStage;
            if (instance != null)
            {
                currentStage = header.Stages.FirstOrDefault(s => s.Id == instance.CurrentStageId)
                               ?? header.Stages.FirstOrDefault(s => string.Equals(s.StageName, instance.CurrentStageName, StringComparison.OrdinalIgnoreCase))
                               ?? header.Stages.FirstOrDefault(s => s.IsInitialStage)
                               ?? header.Stages.OrderBy(s => s.StageOrder).First();
            }
            else
            {
                currentStage = header.Stages.FirstOrDefault(s => s.IsInitialStage)
                               ?? header.Stages.OrderBy(s => s.StageOrder).First();
            }

            var currentUser = await GetCurrentUserRoleInfoAsync(connection, _userInfo.UserId);
            var history = !string.IsNullOrWhiteSpace(recordId)
                ? (await connection.QueryAsync<WorkflowHistoryModel>(
                    WorkflowSQLQueries.GetHistoryByTableAndRecord,
                    new { TableName = tableName, RecordId = recordId })).ToList()
                : new List<WorkflowHistoryModel>();

            bool isLocked = instance?.IsLocked ?? currentStage.IsFinalLockStage;
            bool isInitial = instance?.IsInitialStage ?? currentStage.IsInitialStage;
            bool isEditable = !isLocked && isInitial;
            string? lockReason = null;

            if (isLocked)
                lockReason = $"This record is '{currentStage.StageName}' (Locked & Approved) and cannot be modified.";
            else if (!isInitial)
                lockReason = $"This record is currently in '{currentStage.StageName}' stage and is read-only. Send back to the initial stage to edit.";

            var outgoingTransitions = header.Transitions
                .Where(t => t.FromStageId == currentStage.Id)
                .Select(t => BuildTransitionActionDto(header, currentStage, t, instance, currentUser))
                .ToList();

            return new WorkflowRecordStatusDto
            {
                IsWorkflowEnabled = true,
                WorkflowHeaderId = header.Id,
                WorkflowName = header.Name,
                EnforceMakerChecker = header.EnforceMakerChecker,
                InstanceId = instance?.Id ?? 0,
                FormId = header.FormId,
                TableName = tableName ?? string.Empty,
                RecordId = recordId ?? string.Empty,
                CurrentStageId = currentStage.Id,
                CurrentStageName = currentStage.StageName,
                BadgeColor = string.IsNullOrWhiteSpace(currentStage.BadgeColor) ? "secondary" : currentStage.BadgeColor,
                IsInitialStage = isInitial,
                IsLocked = isLocked,
                MakerUserId = instance?.MakerUserId,
                CurrentAssigneeRole = currentStage.RoleName,
                IsRecordEditable = isEditable,
                IsRecordDeletable = isEditable,
                LockReason = lockReason,
                Stages = header.Stages.OrderBy(s => s.StageOrder).ToList(),
                AvailableTransitions = outgoingTransitions,
                History = history
            };
        }

        public async Task<Dictionary<string, WorkflowBatchStatusItem>> GetBatchStatusesAsync(int formId, string tableName, List<string> recordIds)
        {
            var result = new Dictionary<string, WorkflowBatchStatusItem>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(tableName) || recordIds == null || recordIds.Count == 0)
                return result;

            var header = await GetWorkflowByFormOrTableAsync(formId, tableName);
            if (header == null || !header.IsActive)
                return result;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var cleanIds = recordIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
            if (cleanIds.Count == 0)
                return result;

            var rows = await connection.QueryAsync<WorkflowBatchStatusItem>(
                WorkflowSQLQueries.GetInstancesBatch,
                new { TableName = tableName, RecordIds = cleanIds });

            foreach (var row in rows)
            {
                result[row.RecordId] = row;
            }

            var initialStage = header.Stages.FirstOrDefault(s => s.IsInitialStage)
                               ?? header.Stages.OrderBy(s => s.StageOrder).FirstOrDefault();

            if (initialStage != null)
            {
                foreach (var id in cleanIds)
                {
                    if (!result.ContainsKey(id))
                    {
                        result[id] = new WorkflowBatchStatusItem
                        {
                            RecordId = id,
                            CurrentStageName = initialStage.StageName,
                            BadgeColor = string.IsNullOrWhiteSpace(initialStage.BadgeColor) ? "secondary" : initialStage.BadgeColor,
                            IsLocked = initialStage.IsFinalLockStage,
                            IsInitialStage = initialStage.IsInitialStage,
                            CurrentAssigneeRole = initialStage.RoleName
                        };
                    }
                }
            }

            return result;
        }

        public async Task EnsureRecordEditableAsync(string tableName, string recordId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var instance = await connection.QueryFirstOrDefaultAsync<WorkflowInstanceModel>(
                WorkflowSQLQueries.GetInstanceByTableAndRecord,
                new { TableName = tableName, RecordId = recordId });

            if (instance == null)
                return;

            var header = await GetWorkflowByFormOrTableAsync(instance.FormId, tableName);
            if (header == null || !header.IsActive)
                return;

            if (instance.IsLocked)
                throw new InvalidOperationException($"Record is '{instance.CurrentStageName}' (Approved & Locked) and cannot be modified.");

            if (!instance.IsInitialStage)
                throw new InvalidOperationException($"Record is currently in '{instance.CurrentStageName}' stage and cannot be edited directly. Send it back to the initial stage first.");
        }

        public async Task EnsureRecordDeletableAsync(string tableName, string recordId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var instance = await connection.QueryFirstOrDefaultAsync<WorkflowInstanceModel>(
                WorkflowSQLQueries.GetInstanceByTableAndRecord,
                new { TableName = tableName, RecordId = recordId });

            if (instance == null)
                return;

            var header = await GetWorkflowByFormOrTableAsync(instance.FormId, tableName);
            if (header == null || !header.IsActive)
                return;

            if (instance.IsLocked)
                throw new InvalidOperationException($"Record is '{instance.CurrentStageName}' (Approved & Locked) and cannot be deleted.");

            if (!instance.IsInitialStage)
                throw new InvalidOperationException($"Record is currently in '{instance.CurrentStageName}' stage and cannot be deleted.");
        }

        public async Task CleanupWorkflowInstanceAsync(string tableName, string recordId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);
            await connection.ExecuteAsync(WorkflowSQLQueries.DeleteInstanceAndHistory,
                new { TableName = tableName, RecordId = recordId });
        }

        public async Task<ExecuteWorkflowTransitionResult> ExecuteTransitionAsync(ExecuteWorkflowTransitionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.TableName) || string.IsNullOrWhiteSpace(request.RecordId))
                throw new ArgumentException("TableName and RecordId are required.");

            var header = await GetWorkflowByFormOrTableAsync(request.FormId, request.TableName)
                         ?? throw new KeyNotFoundException("No active workflow found for this form.");

            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var instance = await connection.QueryFirstOrDefaultAsync<WorkflowInstanceModel>(
                    WorkflowSQLQueries.GetInstanceByTableAndRecord,
                    new { TableName = request.TableName, RecordId = request.RecordId },
                    transaction);

                var initialStage = header.Stages.FirstOrDefault(s => s.IsInitialStage)
                                   ?? header.Stages.OrderBy(s => s.StageOrder).First();

                if (instance == null)
                {
                    int newInstanceId = await connection.ExecuteScalarAsync<int>(WorkflowSQLQueries.InsertInstance, new
                    {
                        WorkflowHeaderId = header.Id,
                        FormId = header.FormId,
                        TableName = request.TableName,
                        RecordId = request.RecordId,
                        CurrentStageId = initialStage.Id,
                        CurrentStageName = initialStage.StageName,
                        BadgeColor = string.IsNullOrWhiteSpace(initialStage.BadgeColor) ? "secondary" : initialStage.BadgeColor,
                        IsLocked = initialStage.IsFinalLockStage,
                        IsInitialStage = initialStage.IsInitialStage,
                        MakerUserId = _userInfo.UserId,
                        CurrentAssigneeRole = initialStage.RoleName,
                        CreatedBy = _userInfo.UserId
                    }, transaction);

                    instance = new WorkflowInstanceModel
                    {
                        Id = newInstanceId,
                        WorkflowHeaderId = header.Id,
                        FormId = header.FormId,
                        TableName = request.TableName,
                        RecordId = request.RecordId,
                        CurrentStageId = initialStage.Id,
                        CurrentStageName = initialStage.StageName,
                        BadgeColor = initialStage.BadgeColor,
                        IsLocked = initialStage.IsFinalLockStage,
                        IsInitialStage = initialStage.IsInitialStage,
                        MakerUserId = _userInfo.UserId,
                        CurrentAssigneeRole = initialStage.RoleName
                    };
                }

                if (instance.IsLocked)
                    throw new InvalidOperationException($"Record is already in final locked stage '{instance.CurrentStageName}'.");

                var currentStage = header.Stages.FirstOrDefault(s => s.Id == instance.CurrentStageId)
                                   ?? header.Stages.FirstOrDefault(s => string.Equals(s.StageName, instance.CurrentStageName, StringComparison.OrdinalIgnoreCase))
                                   ?? initialStage;

                var transition = header.Transitions.FirstOrDefault(t => t.Id == request.TransitionId && t.FromStageId == currentStage.Id)
                                 ?? throw new InvalidOperationException($"Requested workflow transition is not valid from stage '{currentStage.StageName}'.");

                var toStage = header.Stages.FirstOrDefault(s => s.Id == transition.ToStageId)
                              ?? throw new KeyNotFoundException("Destination workflow stage not found.");

                var currentUser = await GetCurrentUserRoleInfoAsync(connection, _userInfo.UserId, transaction);

                var check = BuildTransitionActionDto(header, currentStage, transition, instance, currentUser);
                if (!check.CanExecute)
                    throw new UnauthorizedAccessException(check.DisabledReason ?? "You are not authorized to perform this workflow action.");

                if (transition.RequiresComments && string.IsNullOrWhiteSpace(request.Comments))
                    throw new ValidationException($"Comments are required for action '{transition.ButtonLabel}'.");

                int? makerToPersist = instance.MakerUserId ?? (currentStage.IsInitialStage ? _userInfo.UserId : null);

                await connection.ExecuteAsync(WorkflowSQLQueries.UpdateInstance, new
                {
                    Id = instance.Id,
                    CurrentStageId = toStage.Id,
                    CurrentStageName = toStage.StageName,
                    BadgeColor = string.IsNullOrWhiteSpace(toStage.BadgeColor) ? "secondary" : toStage.BadgeColor,
                    IsLocked = toStage.IsFinalLockStage,
                    IsInitialStage = toStage.IsInitialStage,
                    CurrentAssigneeRole = toStage.RoleName,
                    MakerUserId = makerToPersist,
                    ModifiedBy = _userInfo.UserId
                }, transaction);

                await connection.ExecuteAsync(WorkflowSQLQueries.InsertHistory, new
                {
                    WorkflowInstanceId = instance.Id,
                    WorkflowHeaderId = header.Id,
                    TableName = request.TableName,
                    RecordId = request.RecordId,
                    FromStageId = currentStage.Id,
                    FromStageName = currentStage.StageName,
                    ToStageId = toStage.Id,
                    ToStageName = toStage.StageName,
                    ActionName = transition.ActionName,
                    Comments = request.Comments?.Trim(),
                    ActionByUserId = _userInfo.UserId,
                    ActionByUserName = currentUser?.FullName ?? _userInfo.Email ?? "User",
                    ActionByRoleName = currentUser?.RoleName
                }, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }

            var updatedStatus = await GetRecordStatusAsync(request.FormId, request.TableName, request.RecordId);
            return new ExecuteWorkflowTransitionResult
            {
                Success = true,
                Message = $"Workflow moved to '{updatedStatus.CurrentStageName}'.",
                Status = updatedStatus
            };
        }

        public async Task<List<WorkflowInstanceModel>> GetPendingApprovalsForCurrentUserAsync()
        {
            using var connection = _context.CreateConnection();
            await EnsureSchemaInternalAsync(connection);

            var currentUser = await GetCurrentUserRoleInfoAsync(connection, _userInfo.UserId);
            var instances = (await connection.QueryAsync<WorkflowInstanceModel>(WorkflowSQLQueries.GetActiveNonLockedInstances)).ToList();

            return instances
                .Where(i => DoesUserMatchStageRole(i.CurrentAssigneeRole, currentUser?.RoleName, currentUser?.IsAdministrator ?? false))
                .ToList();
        }

        private WorkflowTransitionActionDto BuildTransitionActionDto(
            WorkflowHeaderModel header,
            WorkflowStageModel currentStage,
            WorkflowTransitionModel transition,
            WorkflowInstanceModel? instance,
            CurrentUserRoleInfo? currentUser)
        {
            var toStage = header.Stages.FirstOrDefault(s => s.Id == transition.ToStageId);
            bool canExecute = true;
            string? disabledReason = null;

            bool roleMatches = DoesUserMatchStageRole(currentStage.RoleName, currentUser?.RoleName, currentUser?.IsAdministrator ?? false);
            if (!roleMatches)
            {
                canExecute = false;
                disabledReason = $"Requires '{currentStage.RoleName}' role (your role: '{currentUser?.RoleName ?? "Unknown"}').";
            }
            else if (header.EnforceMakerChecker &&
                     !currentStage.IsInitialStage &&
                     instance?.MakerUserId != null &&
                     _userInfo.UserId.HasValue &&
                     instance.MakerUserId.Value == _userInfo.UserId.Value)
            {
                canExecute = false;
                disabledReason = "Maker-Checker policy: You cannot review or approve a record you created/submitted.";
            }

            return new WorkflowTransitionActionDto
            {
                TransitionId = transition.Id,
                ActionName = transition.ActionName,
                ButtonLabel = transition.ButtonLabel,
                ButtonColor = string.IsNullOrWhiteSpace(transition.ButtonColor) ? "primary" : transition.ButtonColor,
                RequiresComments = transition.RequiresComments,
                ToStageId = transition.ToStageId,
                ToStageName = toStage?.StageName ?? transition.ToStageName ?? string.Empty,
                CanExecute = canExecute,
                DisabledReason = disabledReason
            };
        }

        private static bool DoesUserMatchStageRole(string? stageRoleName, string? userRoleName, bool isAdministrator)
        {
            if (isAdministrator)
                return true;

            if (string.IsNullOrWhiteSpace(stageRoleName))
                return true;

            if (string.IsNullOrWhiteSpace(userRoleName))
                return false;

            var allowedRoles = stageRoleName
                .Split(new[] { ',', ';', '/' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim());

            return allowedRoles.Any(r => string.Equals(r, userRoleName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private async Task<CurrentUserRoleInfo?> GetCurrentUserRoleInfoAsync(IDbConnection connection, int? userId, IDbTransaction? transaction = null)
        {
            if (userId.HasValue && userId.Value > 0)
            {
                var info = await connection.QueryFirstOrDefaultAsync<CurrentUserRoleInfo>(
                    WorkflowSQLQueries.GetUserRoleInfo, new { UserId = userId.Value }, transaction);
                if (info != null)
                    return info;
            }

            if (_userInfo.RoleId.HasValue && _userInfo.RoleId.Value > 0)
            {
                var role = await connection.QueryFirstOrDefaultAsync<dynamic>(
                    WorkflowSQLQueries.GetRoleById, new { RoleId = _userInfo.RoleId.Value }, transaction);
                if (role != null)
                {
                    return new CurrentUserRoleInfo
                    {
                        UserId = _userInfo.UserId ?? 0,
                        FullName = $"{_userInfo.FirstName} {_userInfo.LastName}".Trim(),
                        Email = _userInfo.Email,
                        RoleId = _userInfo.RoleId,
                        RoleName = (string?)role.Name,
                        IsAdministrator = Convert.ToBoolean(role.IsAdministrator)
                    };
                }
            }

            return null;
        }
    }
}
