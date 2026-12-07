using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AcademicCouncilMeeting;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AcademicCouncilMeeting.Commands;
using AutoMapper;
using Entities.Models.AcademicCouncilMeeting;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AcademicCouncilMeeting.Handlers
{
    public class CreateAcademicCouncilMeetingFormCommandHandler : IRequestHandler<CreateAcademicCouncilMeetingFormCommand, CreationResponseModel<Int32>>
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

        public CreateAcademicCouncilMeetingFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicCouncilMeetingFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.academiccouncilmeeting?? throw new ArgumentNullException(nameof(request.academiccouncilmeeting));
            var academiccouncilmeeting = _mapper.Map<AcademicCouncilMeetingModel>(dto);

            await _academiccouncilmeetingActions.ExecuteAllActionsAsync(academiccouncilmeeting, "AcademicCouncilMeetingForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(academiccouncilmeeting, "AcademicCouncilMeetingForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(academiccouncilmeeting.Meetingcode) && academiccouncilmeeting.Meetingcode.Length > 40)
                throw new InvalidOperationException("Council Meeting No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(academiccouncilmeeting.Bodytype) && academiccouncilmeeting.Bodytype.Length > 50)
                throw new InvalidOperationException("Council (AcademicCouncil / BoardOfStudies / IQAC) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(academiccouncilmeeting.Meetingstatus) && academiccouncilmeeting.Meetingstatus.Length > 30)
                throw new InvalidOperationException("Status (Scheduled / MinutesPublished) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(academiccouncilmeeting, "AcademicCouncilMeeting", 56);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAcademicCouncilMeetingForm(academiccouncilmeeting);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            academiccouncilmeeting.ID = result.Id;

            List<string> reportNames = await _academiccouncilmeetingActions.ExecuteAllActionsAsync(academiccouncilmeeting, "AcademicCouncilMeetingForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(56, "AcademicCouncilMeeting", result.Id.ToString()!, academiccouncilmeeting.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AcademicCouncilMeeting", result.Id.ToString()!, academiccouncilmeeting, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
