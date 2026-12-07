using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.UniversityEvent;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.UniversityEvent.Commands;
using AutoMapper;
using Entities.Models.UniversityEvent;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class CreateUniversityEventFormCommandHandler : IRequestHandler<CreateUniversityEventFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IUniversityEvent _context;
        private readonly UniversityEventRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UniversityEventActions _universityeventActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateUniversityEventFormCommandHandler(
            IUniversityEvent context, UniversityEventRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,UniversityEventActions universityeventActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _universityeventActions = universityeventActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateUniversityEventFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.universityevent?? throw new ArgumentNullException(nameof(request.universityevent));
            var universityevent = _mapper.Map<UniversityEventModel>(dto);

            await _universityeventActions.ExecuteAllActionsAsync(universityevent, "UniversityEventForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(universityevent, "UniversityEventForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(universityevent.Eventcode) && universityevent.Eventcode.Length > 30)
                throw new InvalidOperationException("Event Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(universityevent.Eventtitle) && universityevent.Eventtitle.Length > 160)
                throw new InvalidOperationException("Conference / Convocation / Workshop Title length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(universityevent.Eventcategory) && universityevent.Eventcategory.Length > 50)
                throw new InvalidOperationException("Type (Convocation / Conference / Seminar / Cultural / AcademicCouncil) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(universityevent.Eventstatus) && universityevent.Eventstatus.Length > 30)
                throw new InvalidOperationException("Status (Scheduled / Completed) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(universityevent, "UniversityEvent", 51);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateUniversityEventForm(universityevent);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            universityevent.ID = result.Id;

            List<string> reportNames = await _universityeventActions.ExecuteAllActionsAsync(universityevent, "UniversityEventForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(51, "UniversityEvent", result.Id.ToString()!, universityevent.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("UniversityEvent", result.Id.ToString()!, universityevent, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
