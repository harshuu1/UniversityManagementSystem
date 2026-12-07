using MediatR;
using Interfaces;
using Application.Modules.FacultyMember.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FacultyMember.Handlers
{
    public class CreateFacultyMemberHandler(IFacultyMember context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFacultyMemberCommand, CreationResponseModel<Int32>>
    {
        private readonly IFacultyMember _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFacultyMemberCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FacultyMember, "FacultyMember");
            var result = await _context.CreateFacultyMember(request.FacultyMember);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FacultyMember", result.Id.ToString()!, request.FacultyMember.CREATEDBY);
                await _auditLog.LogCreateAsync("FacultyMember", result.Id.ToString()!, request.FacultyMember);
            }
            return result!;
        }
    }
}
