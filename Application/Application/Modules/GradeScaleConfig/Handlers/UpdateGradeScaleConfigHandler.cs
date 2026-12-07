using MediatR;
using Interfaces;
using Application.Modules.GradeScaleConfig.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class UpdateGradeScaleConfigHandler(IGradeScaleConfig context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateGradeScaleConfigCommand, CreationResponseModel<Int32>>
    {
        private readonly IGradeScaleConfig _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateGradeScaleConfigCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("GradeScaleConfig", request.GradeScaleConfig.ID.ToString()!);
            var existingForPerms = await _context.GetGradeScaleConfigById(request.GradeScaleConfig.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.GradeScaleConfig, existingForPerms, "GradeScaleConfig");
            var result = await _context.UpdateGradeScaleConfig(request.GradeScaleConfig);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("GradeScaleConfig", request.GradeScaleConfig.ID.ToString()!, existingForPerms, request.GradeScaleConfig);
            }
            return result!;
        }
    }
}
