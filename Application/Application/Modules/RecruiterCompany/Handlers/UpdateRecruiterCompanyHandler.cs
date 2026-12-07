using MediatR;
using Interfaces;
using Application.Modules.RecruiterCompany.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class UpdateRecruiterCompanyHandler(IRecruiterCompany context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateRecruiterCompanyCommand, CreationResponseModel<Int32>>
    {
        private readonly IRecruiterCompany _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRecruiterCompanyCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("RecruiterCompany", request.RecruiterCompany.ID.ToString()!);
            var existingForPerms = await _context.GetRecruiterCompanyById(request.RecruiterCompany.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.RecruiterCompany, existingForPerms, "RecruiterCompany");
            var result = await _context.UpdateRecruiterCompany(request.RecruiterCompany);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("RecruiterCompany", request.RecruiterCompany.ID.ToString()!, existingForPerms, request.RecruiterCompany);
            }
            return result!;
        }
    }
}
