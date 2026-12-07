using MediatR;
using Interfaces;
using Application.Modules.LibraryBook.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LibraryBook.Handlers
{
    public class UpdateLibraryBookHandler(ILibraryBook context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateLibraryBookCommand, CreationResponseModel<Int32>>
    {
        private readonly ILibraryBook _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLibraryBookCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("LibraryBook", request.LibraryBook.ID.ToString()!);
            var existingForPerms = await _context.GetLibraryBookById(request.LibraryBook.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.LibraryBook, existingForPerms, "LibraryBook");
            var result = await _context.UpdateLibraryBook(request.LibraryBook);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("LibraryBook", request.LibraryBook.ID.ToString()!, existingForPerms, request.LibraryBook);
            }
            return result!;
        }
    }
}
