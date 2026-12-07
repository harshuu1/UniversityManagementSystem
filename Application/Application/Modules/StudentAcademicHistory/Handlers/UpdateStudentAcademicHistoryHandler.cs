using MediatR;
using Interfaces;
using Application.Modules.StudentAcademicHistory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class UpdateStudentAcademicHistoryHandler(IStudentAcademicHistory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateStudentAcademicHistoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IStudentAcademicHistory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateStudentAcademicHistoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("StudentAcademicHistory", request.StudentAcademicHistory.ID.ToString()!);
            var existingForPerms = await _context.GetStudentAcademicHistoryById(request.StudentAcademicHistory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.StudentAcademicHistory, existingForPerms, "StudentAcademicHistory");
            var result = await _context.UpdateStudentAcademicHistory(request.StudentAcademicHistory);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("StudentAcademicHistory", request.StudentAcademicHistory.ID.ToString()!, existingForPerms, request.StudentAcademicHistory);
            }
            return result!;
        }
    }
}
