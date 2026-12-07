using MediatR;
using Interfaces;
using Application.Modules.AcademicSubject.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class UpdateAcademicSubjectHandler(IAcademicSubject context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAcademicSubjectCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicSubject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicSubjectCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AcademicSubject", request.AcademicSubject.ID.ToString()!);
            var existingForPerms = await _context.GetAcademicSubjectById(request.AcademicSubject.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AcademicSubject, existingForPerms, "AcademicSubject");
            var result = await _context.UpdateAcademicSubject(request.AcademicSubject);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AcademicSubject", request.AcademicSubject.ID.ToString()!, existingForPerms, request.AcademicSubject);
            }
            return result!;
        }
    }
}
