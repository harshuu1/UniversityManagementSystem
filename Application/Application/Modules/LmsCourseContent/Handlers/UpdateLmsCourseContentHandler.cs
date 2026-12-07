using MediatR;
using Interfaces;
using Application.Modules.LmsCourseContent.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class UpdateLmsCourseContentHandler(ILmsCourseContent context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateLmsCourseContentCommand, CreationResponseModel<Int32>>
    {
        private readonly ILmsCourseContent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLmsCourseContentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("LmsCourseContent", request.LmsCourseContent.ID.ToString()!);
            var existingForPerms = await _context.GetLmsCourseContentById(request.LmsCourseContent.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.LmsCourseContent, existingForPerms, "LmsCourseContent");
            var result = await _context.UpdateLmsCourseContent(request.LmsCourseContent);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("LmsCourseContent", request.LmsCourseContent.ID.ToString()!, existingForPerms, request.LmsCourseContent);
            }
            return result!;
        }
    }
}
