using MediatR;
using Interfaces;
using Application.Modules.AlumniProfile.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class UpdateAlumniProfileHandler(IAlumniProfile context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAlumniProfileCommand, CreationResponseModel<Int32>>
    {
        private readonly IAlumniProfile _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAlumniProfileCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AlumniProfile", request.AlumniProfile.ID.ToString()!);
            var existingForPerms = await _context.GetAlumniProfileById(request.AlumniProfile.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AlumniProfile, existingForPerms, "AlumniProfile");
            var result = await _context.UpdateAlumniProfile(request.AlumniProfile);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AlumniProfile", request.AlumniProfile.ID.ToString()!, existingForPerms, request.AlumniProfile);
            }
            return result!;
        }
    }
}
