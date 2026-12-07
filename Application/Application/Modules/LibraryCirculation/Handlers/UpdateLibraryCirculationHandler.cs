using MediatR;
using Interfaces;
using Application.Modules.LibraryCirculation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LibraryCirculation.Handlers
{
    public class UpdateLibraryCirculationHandler(ILibraryCirculation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateLibraryCirculationCommand, CreationResponseModel<Int32>>
    {
        private readonly ILibraryCirculation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLibraryCirculationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("LibraryCirculation", request.LibraryCirculation.ID.ToString()!);
            var existingForPerms = await _context.GetLibraryCirculationById(request.LibraryCirculation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.LibraryCirculation, existingForPerms, "LibraryCirculation");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.LibraryCirculation, "FineAmount", "MAX(0, OverdueDays * DailyFineRate)", null);
            var result = await _context.UpdateLibraryCirculation(request.LibraryCirculation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("LibraryCirculation", request.LibraryCirculation.ID.ToString()!, existingForPerms, request.LibraryCirculation);
            }
            return result!;
        }
    }
}
