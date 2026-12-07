using System.Collections.Generic;
using System.Threading.Tasks;
using Entities.Models.Workflow;

namespace Interfaces
{
    public interface IWorkflow
    {
        Task EnsureWorkflowSchemaAsync();
        Task<WorkflowHeaderModel?> GetWorkflowByFormOrTableAsync(int formId, string? tableName = null);
        Task<WorkflowRecordStatusDto> GetRecordStatusAsync(int formId, string tableName, string recordId);
        Task<Dictionary<string, WorkflowBatchStatusItem>> GetBatchStatusesAsync(int formId, string tableName, List<string> recordIds);
        Task InitializeWorkflowIfEnabledAsync(int formId, string tableName, string recordId, int? makerUserId);
        Task EnsureRecordEditableAsync(string tableName, string recordId);
        Task EnsureRecordDeletableAsync(string tableName, string recordId);
        Task CleanupWorkflowInstanceAsync(string tableName, string recordId);
        Task<ExecuteWorkflowTransitionResult> ExecuteTransitionAsync(ExecuteWorkflowTransitionRequest request);
        Task<List<WorkflowInstanceModel>> GetPendingApprovalsForCurrentUserAsync();
    }
}
