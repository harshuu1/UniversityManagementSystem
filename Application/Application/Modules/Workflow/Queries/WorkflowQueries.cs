using System.Collections.Generic;
using Entities.Models.Workflow;
using MediatR;

namespace Application.Modules.Workflow.Queries
{
    public static class WorkflowQueries
    {
        public sealed record GetWorkflowByFormQuery(int FormId, string? TableName)
            : IRequest<WorkflowHeaderModel?>;

        public sealed record GetWorkflowRecordStatusQuery(int FormId, string TableName, string RecordId)
            : IRequest<WorkflowRecordStatusDto>;

        public sealed record GetWorkflowBatchStatusesQuery(int FormId, string TableName, List<string> RecordIds)
            : IRequest<Dictionary<string, WorkflowBatchStatusItem>>;

        public sealed record GetPendingApprovalsQuery()
            : IRequest<List<WorkflowInstanceModel>>;
    }
}
