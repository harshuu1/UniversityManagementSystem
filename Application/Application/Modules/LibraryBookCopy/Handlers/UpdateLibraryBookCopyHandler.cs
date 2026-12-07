using MediatR;
using Interfaces;
using Application.Modules.LibraryBookCopy.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LibraryBookCopy.Handlers
{
    public class UpdateLibraryBookCopyHandler(ILibraryBookCopy context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateLibraryBookCopyCommand, CreationResponseModel<Int32>>
    {
        private readonly ILibraryBookCopy _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLibraryBookCopyCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("LibraryBookCopy", request.LibraryBookCopy.ID.ToString()!);
            var existingForPerms = await _context.GetLibraryBookCopyById(request.LibraryBookCopy.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.LibraryBookCopy, existingForPerms, "LibraryBookCopy");
            var result = await _context.UpdateLibraryBookCopy(request.LibraryBookCopy);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("LibraryBookCopy", request.LibraryBookCopy.ID.ToString()!, existingForPerms, request.LibraryBookCopy);
            }
            return result!;
        }
    }
}
