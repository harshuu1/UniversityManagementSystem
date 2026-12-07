using MediatR;
using Interfaces;
using Application.Modules.GradeScaleConfig.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class CreateGradeScaleConfigHandler(IGradeScaleConfig context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateGradeScaleConfigCommand, CreationResponseModel<Int32>>
    {
        private readonly IGradeScaleConfig _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateGradeScaleConfigCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.GradeScaleConfig, "GradeScaleConfig");
            var result = await _context.CreateGradeScaleConfig(request.GradeScaleConfig);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "GradeScaleConfig", result.Id.ToString()!, request.GradeScaleConfig.CREATEDBY);
                await _auditLog.LogCreateAsync("GradeScaleConfig", result.Id.ToString()!, request.GradeScaleConfig);
            }
            return result!;
        }
    }
}
