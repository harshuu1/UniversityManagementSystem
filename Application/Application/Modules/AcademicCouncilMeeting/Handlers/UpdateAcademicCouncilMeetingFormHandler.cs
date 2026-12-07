using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AcademicCouncilMeeting;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.AcademicCouncilMeeting;
using Application.Modules.AcademicCouncilMeeting.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class UpdateAcademicCouncilMeetingFormCommandHandler : IRequestHandler<UpdateAcademicCouncilMeetingFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAcademicCouncilMeeting _context;
        private readonly AcademicCouncilMeetingRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AcademicCouncilMeetingActions _academiccouncilmeetingActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateAcademicCouncilMeetingFormCommandHandler(
            IAcademicCouncilMeeting context, AcademicCouncilMeetingRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AcademicCouncilMeetingActions academiccouncilmeetingActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
        {
            _context = context;
            _rule = rule;
            _mapper = mapper;
            _mailService = mailService;
             _mailMethodService = mailMethodService;
            _env = env;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _reportsService = reportsService;
            _academiccouncilmeetingActions = academiccouncilmeetingActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicCouncilMeetingFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.academiccouncilmeeting?? throw new ArgumentNullException(nameof(request.academiccouncilmeeting));
            var academiccouncilmeeting = _mapper.Map<AcademicCouncilMeetingModel>(dto);
                if (academiccouncilmeeting.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("AcademicCouncilMeeting", academiccouncilmeeting.ID.ToString()!);

            await _academiccouncilmeetingActions.ExecuteAllActionsAsync(academiccouncilmeeting, "AcademicCouncilMeetingForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(academiccouncilmeeting, "AcademicCouncilMeetingForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(academiccouncilmeeting.Meetingcode) && academiccouncilmeeting.Meetingcode.Length > 40) throw new InvalidOperationException("Council Meeting No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(academiccouncilmeeting.Bodytype) && academiccouncilmeeting.Bodytype.Length > 50) throw new InvalidOperationException("Council (AcademicCouncil / BoardOfStudies / IQAC) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(academiccouncilmeeting.Meetingstatus) && academiccouncilmeeting.Meetingstatus.Length > 30) throw new InvalidOperationException("Status (Scheduled / MinutesPublished) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetAcademicCouncilMeetingById(academiccouncilmeeting.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(academiccouncilmeeting, existingForPerms, "AcademicCouncilMeeting", 56);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateAcademicCouncilMeetingForm(academiccouncilmeeting);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _academiccouncilmeetingActions.ExecuteAllActionsAsync(academiccouncilmeeting, "AcademicCouncilMeetingForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("AcademicCouncilMeeting", result.Id.ToString()!, existingForPerms, academiccouncilmeeting, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
