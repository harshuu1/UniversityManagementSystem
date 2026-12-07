using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.DisciplinaryCase;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.DisciplinaryCase.Commands;
using AutoMapper;
using Entities.Models.DisciplinaryCase;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class CreateDisciplinaryCaseFormCommandHandler : IRequestHandler<CreateDisciplinaryCaseFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IDisciplinaryCase _context;
        private readonly DisciplinaryCaseRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DisciplinaryCaseActions _disciplinarycaseActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateDisciplinaryCaseFormCommandHandler(
            IDisciplinaryCase context, DisciplinaryCaseRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,DisciplinaryCaseActions disciplinarycaseActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _disciplinarycaseActions = disciplinarycaseActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateDisciplinaryCaseFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.disciplinarycase?? throw new ArgumentNullException(nameof(request.disciplinarycase));
            var disciplinarycase = _mapper.Map<DisciplinaryCaseModel>(dto);

            await _disciplinarycaseActions.ExecuteAllActionsAsync(disciplinarycase, "DisciplinaryCaseForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(disciplinarycase, "DisciplinaryCaseForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(disciplinarycase.Casenumber) && disciplinarycase.Casenumber.Length > 40)
                throw new InvalidOperationException("Case File No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(disciplinarycase.Committeedecision) && disciplinarycase.Committeedecision.Length > 200)
                throw new InvalidOperationException("Hearing Decision length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(disciplinarycase.Casestatus) && disciplinarycase.Casestatus.Length > 30)
                throw new InvalidOperationException("Status (Open / HearingScheduled / Closed) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(disciplinarycase, "DisciplinaryCase", 54);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateDisciplinaryCaseForm(disciplinarycase);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            disciplinarycase.ID = result.Id;

            List<string> reportNames = await _disciplinarycaseActions.ExecuteAllActionsAsync(disciplinarycase, "DisciplinaryCaseForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(54, "DisciplinaryCase", result.Id.ToString()!, disciplinarycase.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("DisciplinaryCase", result.Id.ToString()!, disciplinarycase, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
