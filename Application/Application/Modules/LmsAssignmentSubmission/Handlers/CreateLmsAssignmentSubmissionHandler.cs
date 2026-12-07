using MediatR;
using Interfaces;
using Application.Modules.LmsAssignmentSubmission.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class CreateLmsAssignmentSubmissionHandler(ILmsAssignmentSubmission context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateLmsAssignmentSubmissionCommand, CreationResponseModel<Int32>>
    {
        private readonly ILmsAssignmentSubmission _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateLmsAssignmentSubmissionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.LmsAssignmentSubmission, "LmsAssignmentSubmission");
            var result = await _context.CreateLmsAssignmentSubmission(request.LmsAssignmentSubmission);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "LmsAssignmentSubmission", result.Id.ToString()!, request.LmsAssignmentSubmission.CREATEDBY);
                await _auditLog.LogCreateAsync("LmsAssignmentSubmission", result.Id.ToString()!, request.LmsAssignmentSubmission);
            }
            return result!;
        }
    }
}
