using MediatR;
using Interfaces;
using Application.Modules.AttendanceRecord.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class UpdateAttendanceRecordHandler(IAttendanceRecord context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAttendanceRecordCommand, CreationResponseModel<Int32>>
    {
        private readonly IAttendanceRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAttendanceRecordCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AttendanceRecord", request.AttendanceRecord.ID.ToString()!);
            var existingForPerms = await _context.GetAttendanceRecordById(request.AttendanceRecord.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AttendanceRecord, existingForPerms, "AttendanceRecord");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.AttendanceRecord, "AttendancePercent", "ROUND((AttendedClasses * 100.0) / ConductedClasses, 2)", 2);
            var result = await _context.UpdateAttendanceRecord(request.AttendanceRecord);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AttendanceRecord", request.AttendanceRecord.ID.ToString()!, existingForPerms, request.AttendanceRecord);
            }
            return result!;
        }
    }
}
