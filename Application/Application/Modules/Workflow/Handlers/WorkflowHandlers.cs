using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Entities.Models.Workflow;
using Interfaces;
using MediatR;
using static Application.Modules.Workflow.Commands.WorkflowCommands;
using static Application.Modules.Workflow.Queries.WorkflowQueries;

namespace Application.Modules.Workflow.Handlers
{
    public class GetWorkflowByFormHandler(IWorkflow workflow) : IRequestHandler<GetWorkflowByFormQuery, WorkflowHeaderModel?>
    {
        public Task<WorkflowHeaderModel?> Handle(GetWorkflowByFormQuery request, CancellationToken cancellationToken)
            => workflow.GetWorkflowByFormOrTableAsync(request.FormId, request.TableName);
    }

    public class GetWorkflowRecordStatusHandler(IWorkflow workflow) : IRequestHandler<GetWorkflowRecordStatusQuery, WorkflowRecordStatusDto>
    {
        public Task<WorkflowRecordStatusDto> Handle(GetWorkflowRecordStatusQuery request, CancellationToken cancellationToken)
            => workflow.GetRecordStatusAsync(request.FormId, request.TableName, request.RecordId);
    }

    public class GetWorkflowBatchStatusesHandler(IWorkflow workflow) : IRequestHandler<GetWorkflowBatchStatusesQuery, Dictionary<string, WorkflowBatchStatusItem>>
    {
        public Task<Dictionary<string, WorkflowBatchStatusItem>> Handle(GetWorkflowBatchStatusesQuery request, CancellationToken cancellationToken)
            => workflow.GetBatchStatusesAsync(request.FormId, request.TableName, request.RecordIds);
    }

    public class GetPendingApprovalsHandler(IWorkflow workflow) : IRequestHandler<GetPendingApprovalsQuery, List<WorkflowInstanceModel>>
    {
        public Task<List<WorkflowInstanceModel>> Handle(GetPendingApprovalsQuery request, CancellationToken cancellationToken)
            => workflow.GetPendingApprovalsForCurrentUserAsync();
    }

    public class ExecuteWorkflowTransitionHandler(IWorkflow workflow) : IRequestHandler<ExecuteWorkflowTransitionCommand, ExecuteWorkflowTransitionResult>
    {
        public Task<ExecuteWorkflowTransitionResult> Handle(ExecuteWorkflowTransitionCommand request, CancellationToken cancellationToken)
            => workflow.ExecuteTransitionAsync(request.Request);
    }
}
