using MediatR;
using Interfaces;
using Application.Modules.LibraryCirculation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class CreateLibraryCirculationHandler(ILibraryCirculation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateLibraryCirculationCommand, CreationResponseModel<Int32>>
    {
        private readonly ILibraryCirculation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateLibraryCirculationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.LibraryCirculation, "LibraryCirculation");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.LibraryCirculation, "FineAmount", "MAX(0, OverdueDays * DailyFineRate)", null);
            var result = await _context.CreateLibraryCirculation(request.LibraryCirculation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "LibraryCirculation", result.Id.ToString()!, request.LibraryCirculation.CREATEDBY);
                await _auditLog.LogCreateAsync("LibraryCirculation", result.Id.ToString()!, request.LibraryCirculation);
            }
            return result!;
        }
    }
}
