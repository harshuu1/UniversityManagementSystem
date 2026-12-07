using MediatR;
using Interfaces;
using Application.Modules.StudentAcademicHistory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class CreateStudentAcademicHistoryHandler(IStudentAcademicHistory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateStudentAcademicHistoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IStudentAcademicHistory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateStudentAcademicHistoryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.StudentAcademicHistory, "StudentAcademicHistory");
            var result = await _context.CreateStudentAcademicHistory(request.StudentAcademicHistory);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "StudentAcademicHistory", result.Id.ToString()!, request.StudentAcademicHistory.CREATEDBY);
                await _auditLog.LogCreateAsync("StudentAcademicHistory", result.Id.ToString()!, request.StudentAcademicHistory);
            }
            return result!;
        }
    }
}
