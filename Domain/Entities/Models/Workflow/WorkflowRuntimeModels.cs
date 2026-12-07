using System;
using System.Collections.Generic;

namespace Entities.Models.Workflow
{
    public class WorkflowHeaderModel
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public int TableId { get; set; }
        public string? FormName { get; set; }
        public string? TableName { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public bool EnforceMakerChecker { get; set; } = true;
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public List<WorkflowStageModel> Stages { get; set; } = new();
        public List<WorkflowTransitionModel> Transitions { get; set; } = new();
    }

    public class WorkflowStageModel
    {
        public int Id { get; set; }
        public int WorkflowHeaderId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public int StageOrder { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public bool IsInitialStage { get; set; }
        public bool IsFinalLockStage { get; set; }
        public string BadgeColor { get; set; } = "secondary";
    }

    public class WorkflowTransitionModel
    {
        public int Id { get; set; }
        public int WorkflowHeaderId { get; set; }
        public int FromStageId { get; set; }
        public int ToStageId { get; set; }
        public string ActionName { get; set; } = string.Empty;
        public string ButtonLabel { get; set; } = string.Empty;
        public string ButtonColor { get; set; } = "primary";
        public bool RequiresComments { get; set; } = true;
        public string? FromStageName { get; set; }
        public string? ToStageName { get; set; }
    }

    public class WorkflowInstanceModel
    {
        public int Id { get; set; }
        public int WorkflowHeaderId { get; set; }
        public int FormId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public int CurrentStageId { get; set; }
        public string CurrentStageName { get; set; } = string.Empty;
        public string BadgeColor { get; set; } = "secondary";
        public bool IsLocked { get; set; }
        public bool IsInitialStage { get; set; }
        public int? MakerUserId { get; set; }
        public string? CurrentAssigneeRole { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class WorkflowHistoryModel
    {
        public int Id { get; set; }
        public int WorkflowInstanceId { get; set; }
        public int WorkflowHeaderId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public int? FromStageId { get; set; }
        public string? FromStageName { get; set; }
        public int ToStageId { get; set; }
        public string ToStageName { get; set; } = string.Empty;
        public string ActionName { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public int? ActionByUserId { get; set; }
        public string? ActionByUserName { get; set; }
        public string? ActionByRoleName { get; set; }
        public DateTime ActionDate { get; set; }
    }

    public class WorkflowTransitionActionDto
    {
        public int TransitionId { get; set; }
        public string ActionName { get; set; } = string.Empty;
        public string ButtonLabel { get; set; } = string.Empty;
        public string ButtonColor { get; set; } = "primary";
        public bool RequiresComments { get; set; }
        public int ToStageId { get; set; }
        public string ToStageName { get; set; } = string.Empty;
        public bool CanExecute { get; set; }
        public string? DisabledReason { get; set; }
    }

    public class WorkflowRecordStatusDto
    {
        public bool IsWorkflowEnabled { get; set; }
        public int WorkflowHeaderId { get; set; }
        public string? WorkflowName { get; set; }
        public bool EnforceMakerChecker { get; set; }
        public int InstanceId { get; set; }
        public int FormId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public int CurrentStageId { get; set; }
        public string CurrentStageName { get; set; } = string.Empty;
        public string BadgeColor { get; set; } = "secondary";
        public bool IsInitialStage { get; set; }
        public bool IsLocked { get; set; }
        public int? MakerUserId { get; set; }
        public string? CurrentAssigneeRole { get; set; }
        public bool IsRecordEditable { get; set; } = true;
        public bool IsRecordDeletable { get; set; } = true;
        public string? LockReason { get; set; }
        public List<WorkflowStageModel> Stages { get; set; } = new();
        public List<WorkflowTransitionActionDto> AvailableTransitions { get; set; } = new();
        public List<WorkflowHistoryModel> History { get; set; } = new();
    }

    public class ExecuteWorkflowTransitionRequest
    {
        public int FormId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string RecordId { get; set; } = string.Empty;
        public int TransitionId { get; set; }
        public string? Comments { get; set; }
    }

    public class ExecuteWorkflowTransitionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public WorkflowRecordStatusDto? Status { get; set; }
    }

    public class WorkflowBatchStatusRequest
    {
        public int FormId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public List<string> RecordIds { get; set; } = new();
    }

    public class WorkflowBatchStatusItem
    {
        public string RecordId { get; set; } = string.Empty;
        public string CurrentStageName { get; set; } = string.Empty;
        public string BadgeColor { get; set; } = "secondary";
        public bool IsLocked { get; set; }
        public bool IsInitialStage { get; set; }
        public string? CurrentAssigneeRole { get; set; }
    }
}
