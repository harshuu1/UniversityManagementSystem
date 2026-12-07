using MediatR;
using Interfaces;
using Application.Modules.UniversityEvent.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class UpdateUniversityEventHandler(IUniversityEvent context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateUniversityEventCommand, CreationResponseModel<Int32>>
    {
        private readonly IUniversityEvent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateUniversityEventCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("UniversityEvent", request.UniversityEvent.ID.ToString()!);
            var existingForPerms = await _context.GetUniversityEventById(request.UniversityEvent.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.UniversityEvent, existingForPerms, "UniversityEvent");
            var result = await _context.UpdateUniversityEvent(request.UniversityEvent);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("UniversityEvent", request.UniversityEvent.ID.ToString()!, existingForPerms, request.UniversityEvent);
            }
            return result!;
        }
    }
}
