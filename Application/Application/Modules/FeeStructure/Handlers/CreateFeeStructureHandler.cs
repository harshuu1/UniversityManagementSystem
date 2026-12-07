using MediatR;
using Interfaces;
using Application.Modules.FeeStructure.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FeeStructure.Handlers
{
    public class CreateFeeStructureHandler(IFeeStructure context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFeeStructureCommand, CreationResponseModel<Int32>>
    {
        private readonly IFeeStructure _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFeeStructureCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FeeStructure, "FeeStructure");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.FeeStructure, "TotalSemesterFee", "TuitionFee + ExamFee + DevelopmentFee", null);
            var result = await _context.CreateFeeStructure(request.FeeStructure);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FeeStructure", result.Id.ToString()!, request.FeeStructure.CREATEDBY);
                await _auditLog.LogCreateAsync("FeeStructure", result.Id.ToString()!, request.FeeStructure);
            }
            return result!;
        }
    }
}
