using MediatR;
using Interfaces;
using Application.Modules.CurriculumSubject.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class UpdateCurriculumSubjectHandler(ICurriculumSubject context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCurriculumSubjectCommand, CreationResponseModel<Int32>>
    {
        private readonly ICurriculumSubject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCurriculumSubjectCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("CurriculumSubject", request.CurriculumSubject.ID.ToString()!);
            var existingForPerms = await _context.GetCurriculumSubjectById(request.CurriculumSubject.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.CurriculumSubject, existingForPerms, "CurriculumSubject");
            var result = await _context.UpdateCurriculumSubject(request.CurriculumSubject);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("CurriculumSubject", request.CurriculumSubject.ID.ToString()!, existingForPerms, request.CurriculumSubject);
            }
            return result!;
        }
    }
}
