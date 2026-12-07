using MediatR;
using Interfaces;
using Application.Modules.Curriculum.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Curriculum.Handlers
{
    public class UpdateCurriculumHandler(ICurriculum context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCurriculumCommand, CreationResponseModel<Int32>>
    {
        private readonly ICurriculum _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCurriculumCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("Curriculum", request.Curriculum.ID.ToString()!);
            var existingForPerms = await _context.GetCurriculumById(request.Curriculum.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.Curriculum, existingForPerms, "Curriculum");
            var result = await _context.UpdateCurriculum(request.Curriculum);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("Curriculum", request.Curriculum.ID.ToString()!, existingForPerms, request.Curriculum);
            }
            return result!;
        }
    }
}
