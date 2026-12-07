using MediatR;
using Interfaces;
using Application.Modules.AcademicSubject.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class CreateAcademicSubjectHandler(IAcademicSubject context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAcademicSubjectCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicSubject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicSubjectCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AcademicSubject, "AcademicSubject");
            var result = await _context.CreateAcademicSubject(request.AcademicSubject);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AcademicSubject", result.Id.ToString()!, request.AcademicSubject.CREATEDBY);
                await _auditLog.LogCreateAsync("AcademicSubject", result.Id.ToString()!, request.AcademicSubject);
            }
            return result!;
        }
    }
}
