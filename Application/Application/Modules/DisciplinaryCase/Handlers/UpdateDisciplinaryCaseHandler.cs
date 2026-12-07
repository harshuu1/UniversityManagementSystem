using MediatR;
using Interfaces;
using Application.Modules.DisciplinaryCase.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class UpdateDisciplinaryCaseHandler(IDisciplinaryCase context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateDisciplinaryCaseCommand, CreationResponseModel<Int32>>
    {
        private readonly IDisciplinaryCase _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateDisciplinaryCaseCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("DisciplinaryCase", request.DisciplinaryCase.ID.ToString()!);
            var existingForPerms = await _context.GetDisciplinaryCaseById(request.DisciplinaryCase.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.DisciplinaryCase, existingForPerms, "DisciplinaryCase");
            var result = await _context.UpdateDisciplinaryCase(request.DisciplinaryCase);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("DisciplinaryCase", request.DisciplinaryCase.ID.ToString()!, existingForPerms, request.DisciplinaryCase);
            }
            return result!;
        }
    }
}
