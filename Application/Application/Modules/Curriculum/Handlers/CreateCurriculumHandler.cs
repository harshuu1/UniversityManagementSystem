using MediatR;
using Interfaces;
using Application.Modules.Curriculum.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Curriculum.Handlers
{
    public class CreateCurriculumHandler(ICurriculum context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCurriculumCommand, CreationResponseModel<Int32>>
    {
        private readonly ICurriculum _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCurriculumCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.Curriculum, "Curriculum");
            var result = await _context.CreateCurriculum(request.Curriculum);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "Curriculum", result.Id.ToString()!, request.Curriculum.CREATEDBY);
                await _auditLog.LogCreateAsync("Curriculum", result.Id.ToString()!, request.Curriculum);
            }
            return result!;
        }
    }
}
