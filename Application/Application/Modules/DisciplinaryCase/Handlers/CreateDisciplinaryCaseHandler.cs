using MediatR;
using Interfaces;
using Application.Modules.DisciplinaryCase.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class CreateDisciplinaryCaseHandler(IDisciplinaryCase context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateDisciplinaryCaseCommand, CreationResponseModel<Int32>>
    {
        private readonly IDisciplinaryCase _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateDisciplinaryCaseCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.DisciplinaryCase, "DisciplinaryCase");
            var result = await _context.CreateDisciplinaryCase(request.DisciplinaryCase);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "DisciplinaryCase", result.Id.ToString()!, request.DisciplinaryCase.CREATEDBY);
                await _auditLog.LogCreateAsync("DisciplinaryCase", result.Id.ToString()!, request.DisciplinaryCase);
            }
            return result!;
        }
    }
}
