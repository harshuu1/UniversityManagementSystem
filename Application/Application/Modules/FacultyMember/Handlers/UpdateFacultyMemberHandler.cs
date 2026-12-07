using MediatR;
using Interfaces;
using Application.Modules.FacultyMember.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FacultyMember.Handlers
{
    public class UpdateFacultyMemberHandler(IFacultyMember context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFacultyMemberCommand, CreationResponseModel<Int32>>
    {
        private readonly IFacultyMember _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFacultyMemberCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FacultyMember", request.FacultyMember.ID.ToString()!);
            var existingForPerms = await _context.GetFacultyMemberById(request.FacultyMember.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FacultyMember, existingForPerms, "FacultyMember");
            var result = await _context.UpdateFacultyMember(request.FacultyMember);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FacultyMember", request.FacultyMember.ID.ToString()!, existingForPerms, request.FacultyMember);
            }
            return result!;
        }
    }
}
