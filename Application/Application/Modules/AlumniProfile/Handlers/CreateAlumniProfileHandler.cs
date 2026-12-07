using MediatR;
using Interfaces;
using Application.Modules.AlumniProfile.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AlumniProfile.Handlers
{
    public class CreateAlumniProfileHandler(IAlumniProfile context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAlumniProfileCommand, CreationResponseModel<Int32>>
    {
        private readonly IAlumniProfile _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAlumniProfileCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AlumniProfile, "AlumniProfile");
            var result = await _context.CreateAlumniProfile(request.AlumniProfile);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AlumniProfile", result.Id.ToString()!, request.AlumniProfile.CREATEDBY);
                await _auditLog.LogCreateAsync("AlumniProfile", result.Id.ToString()!, request.AlumniProfile);
            }
            return result!;
        }
    }
}
