using MediatR;
using Interfaces;
using Application.Modules.ClassTimetable.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class UpdateClassTimetableHandler(IClassTimetable context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateClassTimetableCommand, CreationResponseModel<Int32>>
    {
        private readonly IClassTimetable _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateClassTimetableCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ClassTimetable", request.ClassTimetable.ID.ToString()!);
            var existingForPerms = await _context.GetClassTimetableById(request.ClassTimetable.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ClassTimetable, existingForPerms, "ClassTimetable");
            var result = await _context.UpdateClassTimetable(request.ClassTimetable);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ClassTimetable", request.ClassTimetable.ID.ToString()!, existingForPerms, request.ClassTimetable);
            }
            return result!;
        }
    }
}
