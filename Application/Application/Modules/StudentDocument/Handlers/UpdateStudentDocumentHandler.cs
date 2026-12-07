using MediatR;
using Interfaces;
using Application.Modules.StudentDocument.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.StudentDocument.Handlers
{
    public class UpdateStudentDocumentHandler(IStudentDocument context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateStudentDocumentCommand, CreationResponseModel<Int32>>
    {
        private readonly IStudentDocument _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateStudentDocumentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("StudentDocument", request.StudentDocument.ID.ToString()!);
            var existingForPerms = await _context.GetStudentDocumentById(request.StudentDocument.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.StudentDocument, existingForPerms, "StudentDocument");
            var result = await _context.UpdateStudentDocument(request.StudentDocument);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("StudentDocument", request.StudentDocument.ID.ToString()!, existingForPerms, request.StudentDocument);
            }
            return result!;
        }
    }
}
