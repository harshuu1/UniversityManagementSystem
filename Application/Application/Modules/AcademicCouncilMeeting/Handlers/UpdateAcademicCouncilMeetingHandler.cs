using MediatR;
using Interfaces;
using Application.Modules.AcademicCouncilMeeting.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class UpdateAcademicCouncilMeetingHandler(IAcademicCouncilMeeting context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAcademicCouncilMeetingCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicCouncilMeeting _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicCouncilMeetingCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AcademicCouncilMeeting", request.AcademicCouncilMeeting.ID.ToString()!);
            var existingForPerms = await _context.GetAcademicCouncilMeetingById(request.AcademicCouncilMeeting.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AcademicCouncilMeeting, existingForPerms, "AcademicCouncilMeeting");
            var result = await _context.UpdateAcademicCouncilMeeting(request.AcademicCouncilMeeting);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AcademicCouncilMeeting", request.AcademicCouncilMeeting.ID.ToString()!, existingForPerms, request.AcademicCouncilMeeting);
            }
            return result!;
        }
    }
}
