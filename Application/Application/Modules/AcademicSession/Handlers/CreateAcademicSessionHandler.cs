using MediatR;
using Interfaces;
using Application.Modules.AcademicSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicSession.Handlers
{
    public class CreateAcademicSessionHandler(IAcademicSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAcademicSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicSessionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AcademicSession, "AcademicSession");
            var result = await _context.CreateAcademicSession(request.AcademicSession);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AcademicSession", result.Id.ToString()!, request.AcademicSession.CREATEDBY);
                await _auditLog.LogCreateAsync("AcademicSession", result.Id.ToString()!, request.AcademicSession);
            }
            return result!;
        }
    }
}
