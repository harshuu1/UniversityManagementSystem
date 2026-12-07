using MediatR;
using Interfaces;
using Application.Modules.StudentDocument.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.StudentDocument.Handlers
{
    public class CreateStudentDocumentHandler(IStudentDocument context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateStudentDocumentCommand, CreationResponseModel<Int32>>
    {
        private readonly IStudentDocument _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateStudentDocumentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.StudentDocument, "StudentDocument");
            var result = await _context.CreateStudentDocument(request.StudentDocument);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "StudentDocument", result.Id.ToString()!, request.StudentDocument.CREATEDBY);
                await _auditLog.LogCreateAsync("StudentDocument", result.Id.ToString()!, request.StudentDocument);
            }
            return result!;
        }
    }
}
