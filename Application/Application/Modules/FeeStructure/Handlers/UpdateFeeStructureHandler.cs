using MediatR;
using Interfaces;
using Application.Modules.FeeStructure.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeStructure.Handlers
{
    public class UpdateFeeStructureHandler(IFeeStructure context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFeeStructureCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeStructure _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeStructureCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FeeStructure", request.FeeStructure.ID.ToString()!);
            var existingForPerms = await _context.GetFeeStructureById(request.FeeStructure.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FeeStructure, existingForPerms, "FeeStructure");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeStructure, "TotalSemesterFee", "TuitionFee + ExamFee + DevelopmentFee", null);
            var result = await _context.UpdateFeeStructure(request.FeeStructure);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FeeStructure", request.FeeStructure.ID.ToString()!, existingForPerms, request.FeeStructure);
            }
            return result!;
        }
    }
}
