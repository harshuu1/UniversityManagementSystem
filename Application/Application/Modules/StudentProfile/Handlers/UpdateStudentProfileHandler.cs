using MediatR;
using Interfaces;
using Application.Modules.StudentProfile.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.StudentProfile.Handlers
{
    public class UpdateStudentProfileHandler(IStudentProfile context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateStudentProfileCommand, CreationResponseModel<Int32>>
    {
        private readonly IStudentProfile _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateStudentProfileCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("StudentProfile", request.StudentProfile.ID.ToString()!);
            var existingForPerms = await _context.GetStudentProfileById(request.StudentProfile.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.StudentProfile, existingForPerms, "StudentProfile");
            var result = await _context.UpdateStudentProfile(request.StudentProfile);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("StudentProfile", request.StudentProfile.ID.ToString()!, existingForPerms, request.StudentProfile);
            }
            return result!;
        }
    }
}
