using MediatR;
using Interfaces;
using Application.Modules.AcademicProgram.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class CreateAcademicProgramHandler(IAcademicProgram context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAcademicProgramCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicProgram _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicProgramCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AcademicProgram, "AcademicProgram");
            var result = await _context.CreateAcademicProgram(request.AcademicProgram);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AcademicProgram", result.Id.ToString()!, request.AcademicProgram.CREATEDBY);
                await _auditLog.LogCreateAsync("AcademicProgram", result.Id.ToString()!, request.AcademicProgram);
            }
            return result!;
        }
    }
}
