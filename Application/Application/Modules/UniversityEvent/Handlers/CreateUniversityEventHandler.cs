using MediatR;
using Interfaces;
using Application.Modules.UniversityEvent.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class CreateUniversityEventHandler(IUniversityEvent context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateUniversityEventCommand, CreationResponseModel<Int32>>
    {
        private readonly IUniversityEvent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateUniversityEventCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.UniversityEvent, "UniversityEvent");
            var result = await _context.CreateUniversityEvent(request.UniversityEvent);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "UniversityEvent", result.Id.ToString()!, request.UniversityEvent.CREATEDBY);
                await _auditLog.LogCreateAsync("UniversityEvent", result.Id.ToString()!, request.UniversityEvent);
            }
            return result!;
        }
    }
}
