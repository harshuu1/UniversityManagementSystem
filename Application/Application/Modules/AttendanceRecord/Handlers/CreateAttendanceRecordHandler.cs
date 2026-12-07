using MediatR;
using Interfaces;
using Application.Modules.AttendanceRecord.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AttendanceRecord.Handlers
{
    public class CreateAttendanceRecordHandler(IAttendanceRecord context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAttendanceRecordCommand, CreationResponseModel<Int32>>
    {
        private readonly IAttendanceRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAttendanceRecordCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AttendanceRecord, "AttendanceRecord");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.AttendanceRecord, "AttendancePercent", "ROUND((AttendedClasses * 100.0) / ConductedClasses, 2)", 2);
            var result = await _context.CreateAttendanceRecord(request.AttendanceRecord);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AttendanceRecord", result.Id.ToString()!, request.AttendanceRecord.CREATEDBY);
                await _auditLog.LogCreateAsync("AttendanceRecord", result.Id.ToString()!, request.AttendanceRecord);
            }
            return result!;
        }
    }
}
