using MediatR;
using Interfaces;
using Application.Modules.CurriculumSubject.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class CreateCurriculumSubjectHandler(ICurriculumSubject context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCurriculumSubjectCommand, CreationResponseModel<Int32>>
    {
        private readonly ICurriculumSubject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCurriculumSubjectCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.CurriculumSubject, "CurriculumSubject");
            var result = await _context.CreateCurriculumSubject(request.CurriculumSubject);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "CurriculumSubject", result.Id.ToString()!, request.CurriculumSubject.CREATEDBY);
                await _auditLog.LogCreateAsync("CurriculumSubject", result.Id.ToString()!, request.CurriculumSubject);
            }
            return result!;
        }
    }
}
