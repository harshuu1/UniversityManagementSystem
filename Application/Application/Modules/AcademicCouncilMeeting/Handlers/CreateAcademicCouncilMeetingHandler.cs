using MediatR;
using Interfaces;
using Application.Modules.AcademicCouncilMeeting.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class CreateAcademicCouncilMeetingHandler(IAcademicCouncilMeeting context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAcademicCouncilMeetingCommand, CreationResponseModel<Int32>>
    {
        private readonly IAcademicCouncilMeeting _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicCouncilMeetingCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AcademicCouncilMeeting, "AcademicCouncilMeeting");
            var result = await _context.CreateAcademicCouncilMeeting(request.AcademicCouncilMeeting);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AcademicCouncilMeeting", result.Id.ToString()!, request.AcademicCouncilMeeting.CREATEDBY);
                await _auditLog.LogCreateAsync("AcademicCouncilMeeting", result.Id.ToString()!, request.AcademicCouncilMeeting);
            }
            return result!;
        }
    }
}
