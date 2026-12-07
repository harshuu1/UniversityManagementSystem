using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ExamRegistration;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ExamRegistration.Commands;
using AutoMapper;
using Entities.Models.ExamRegistration;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class CreateExamRegistrationFormCommandHandler : IRequestHandler<CreateExamRegistrationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IExamRegistration _context;
        private readonly ExamRegistrationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ExamRegistrationActions _examregistrationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateExamRegistrationFormCommandHandler(
            IExamRegistration context, ExamRegistrationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ExamRegistrationActions examregistrationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _examregistrationActions = examregistrationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateExamRegistrationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.examregistration?? throw new ArgumentNullException(nameof(request.examregistration));
            var examregistration = _mapper.Map<ExamRegistrationModel>(dto);

            await _examregistrationActions.ExecuteAllActionsAsync(examregistration, "ExamRegistrationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(examregistration, "ExamRegistrationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(examregistration.Hallticketno) && examregistration.Hallticketno.Length > 40)
                throw new InvalidOperationException("Hall Ticket / Admit Card No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(examregistration.Seatnumber) && examregistration.Seatnumber.Length > 20)
                throw new InvalidOperationException("Bench / Seat No length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(examregistration.Registrationstatus) && examregistration.Registrationstatus.Length > 30)
                throw new InvalidOperationException("Status (Eligible / HallTicketIssued / Debarred) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(examregistration, "ExamRegistration", 27);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateExamRegistrationForm(examregistration);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            examregistration.ID = result.Id;

            List<string> reportNames = await _examregistrationActions.ExecuteAllActionsAsync(examregistration, "ExamRegistrationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(27, "ExamRegistration", result.Id.ToString()!, examregistration.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ExamRegistration", result.Id.ToString()!, examregistration, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
