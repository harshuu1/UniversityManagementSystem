using MediatR;
using Interfaces;
using Application.Modules.LibraryBook.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LibraryBook.Handlers
{
    public class CreateLibraryBookHandler(ILibraryBook context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateLibraryBookCommand, CreationResponseModel<Int32>>
    {
        private readonly ILibraryBook _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateLibraryBookCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.LibraryBook, "LibraryBook");
            var result = await _context.CreateLibraryBook(request.LibraryBook);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "LibraryBook", result.Id.ToString()!, request.LibraryBook.CREATEDBY);
                await _auditLog.LogCreateAsync("LibraryBook", result.Id.ToString()!, request.LibraryBook);
            }
            return result!;
        }
    }
}
