using MediatR;
using Interfaces;
using Application.Modules.StudentProfile.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.StudentProfile.Handlers
{
    public class CreateStudentProfileHandler(IStudentProfile context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateStudentProfileCommand, CreationResponseModel<Int32>>
    {
        private readonly IStudentProfile _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateStudentProfileCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.StudentProfile, "StudentProfile");
            var result = await _context.CreateStudentProfile(request.StudentProfile);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "StudentProfile", result.Id.ToString()!, request.StudentProfile.CREATEDBY);
                await _auditLog.LogCreateAsync("StudentProfile", result.Id.ToString()!, request.StudentProfile);
            }
            return result!;
        }
    }
}
