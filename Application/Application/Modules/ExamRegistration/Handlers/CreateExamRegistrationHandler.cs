using MediatR;
using Interfaces;
using Application.Modules.ExamRegistration.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class CreateExamRegistrationHandler(IExamRegistration context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateExamRegistrationCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamRegistration _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateExamRegistrationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ExamRegistration, "ExamRegistration");
            var result = await _context.CreateExamRegistration(request.ExamRegistration);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ExamRegistration", result.Id.ToString()!, request.ExamRegistration.CREATEDBY);
                await _auditLog.LogCreateAsync("ExamRegistration", result.Id.ToString()!, request.ExamRegistration);
            }
            return result!;
        }
    }
}
