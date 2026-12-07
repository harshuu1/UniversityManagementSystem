using MediatR;
using Interfaces;
using Application.Modules.LmsCourseContent.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class CreateLmsCourseContentHandler(ILmsCourseContent context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateLmsCourseContentCommand, CreationResponseModel<Int32>>
    {
        private readonly ILmsCourseContent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateLmsCourseContentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.LmsCourseContent, "LmsCourseContent");
            var result = await _context.CreateLmsCourseContent(request.LmsCourseContent);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "LmsCourseContent", result.Id.ToString()!, request.LmsCourseContent.CREATEDBY);
                await _auditLog.LogCreateAsync("LmsCourseContent", result.Id.ToString()!, request.LmsCourseContent);
            }
            return result!;
        }
    }
}
