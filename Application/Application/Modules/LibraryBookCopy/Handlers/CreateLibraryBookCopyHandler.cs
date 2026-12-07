using MediatR;
using Interfaces;
using Application.Modules.LibraryBookCopy.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class CreateLibraryBookCopyHandler(ILibraryBookCopy context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateLibraryBookCopyCommand, CreationResponseModel<Int32>>
    {
        private readonly ILibraryBookCopy _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateLibraryBookCopyCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.LibraryBookCopy, "LibraryBookCopy");
            var result = await _context.CreateLibraryBookCopy(request.LibraryBookCopy);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "LibraryBookCopy", result.Id.ToString()!, request.LibraryBookCopy.CREATEDBY);
                await _auditLog.LogCreateAsync("LibraryBookCopy", result.Id.ToString()!, request.LibraryBookCopy);
            }
            return result!;
        }
    }
}
