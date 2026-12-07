using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AdmissionSession;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AdmissionSession.Commands;
using AutoMapper;
using Entities.Models.AdmissionSession;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class CreateAdmissionSessionFormCommandHandler : IRequestHandler<CreateAdmissionSessionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAdmissionSession _context;
        private readonly AdmissionSessionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AdmissionSessionActions _admissionsessionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateAdmissionSessionFormCommandHandler(
            IAdmissionSession context, AdmissionSessionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AdmissionSessionActions admissionsessionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _admissionsessionActions = admissionsessionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateAdmissionSessionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.admissionsession?? throw new ArgumentNullException(nameof(request.admissionsession));
            var admissionsession = _mapper.Map<AdmissionSessionModel>(dto);

            await _admissionsessionActions.ExecuteAllActionsAsync(admissionsession, "AdmissionSessionForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(admissionsession, "AdmissionSessionForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (admissionsession.Mineligibilitypercent > 999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Minimum Qualifying (%).");
            if (!string.IsNullOrWhiteSpace(admissionsession.Sessioncode) && admissionsession.Sessioncode.Length > 30)
                throw new InvalidOperationException("Admission Cycle Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(admissionsession.Title) && admissionsession.Title.Length > 150)
                throw new InvalidOperationException("Admission Session Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(admissionsession.Sessionstatus) && admissionsession.Sessionstatus.Length > 40)
                throw new InvalidOperationException("Status (Open / Counseling / Closed) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(admissionsession, "AdmissionSession", 16);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAdmissionSessionForm(admissionsession);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            admissionsession.ID = result.Id;

            List<string> reportNames = await _admissionsessionActions.ExecuteAllActionsAsync(admissionsession, "AdmissionSessionForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(16, "AdmissionSession", result.Id.ToString()!, admissionsession.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AdmissionSession", result.Id.ToString()!, admissionsession, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
