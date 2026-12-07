using Entities.Models.Workflow;
using MediatR;

namespace Application.Modules.Workflow.Commands
{
    public static class WorkflowCommands
    {
        public sealed record ExecuteWorkflowTransitionCommand(ExecuteWorkflowTransitionRequest Request)
            : IRequest<ExecuteWorkflowTransitionResult>;
    }
}
