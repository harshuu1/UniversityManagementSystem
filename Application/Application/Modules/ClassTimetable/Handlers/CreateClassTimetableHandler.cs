using MediatR;
using Interfaces;
using Application.Modules.ClassTimetable.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class CreateClassTimetableHandler(IClassTimetable context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateClassTimetableCommand, CreationResponseModel<Int32>>
    {
        private readonly IClassTimetable _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateClassTimetableCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ClassTimetable, "ClassTimetable");
            var result = await _context.CreateClassTimetable(request.ClassTimetable);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ClassTimetable", result.Id.ToString()!, request.ClassTimetable.CREATEDBY);
                await _auditLog.LogCreateAsync("ClassTimetable", result.Id.ToString()!, request.ClassTimetable);
            }
            return result!;
        }
    }
}
