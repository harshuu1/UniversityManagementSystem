using MediatR;
using Interfaces;
using Application.Modules.AcademicSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicSession.Handlers
{
    public class UpdateAcademicSessionHandler(IAcademicSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAcademicSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AcademicSession", request.AcademicSession.ID.ToString()!);
            var existingForPerms = await _context.GetAcademicSessionById(request.AcademicSession.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AcademicSession, existingForPerms, "AcademicSession");
            var result = await _context.UpdateAcademicSession(request.AcademicSession);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AcademicSession", request.AcademicSession.ID.ToString()!, existingForPerms, request.AcademicSession);
            }
            return result!;
        }
    }
}
