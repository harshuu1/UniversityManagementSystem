using MediatR;
using Interfaces;
using Application.Modules.AcademicProgram.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicProgram.Handlers
{
    public class UpdateAcademicProgramHandler(IAcademicProgram context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAcademicProgramCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicProgram _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicProgramCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AcademicProgram", request.AcademicProgram.ID.ToString()!);
            var existingForPerms = await _context.GetAcademicProgramById(request.AcademicProgram.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AcademicProgram, existingForPerms, "AcademicProgram");
            var result = await _context.UpdateAcademicProgram(request.AcademicProgram);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AcademicProgram", request.AcademicProgram.ID.ToString()!, existingForPerms, request.AcademicProgram);
            }
            return result!;
        }
    }
}
