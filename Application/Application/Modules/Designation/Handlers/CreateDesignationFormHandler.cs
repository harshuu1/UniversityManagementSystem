using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.Designation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.Designation.Commands;
using AutoMapper;
using Entities.Models.Designation;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.Designation.Handlers
{
    public class CreateDesignationFormCommandHandler : IRequestHandler<CreateDesignationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IDesignation _context;
        private readonly DesignationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DesignationActions _designationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateDesignationFormCommandHandler(
            IDesignation context, DesignationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,DesignationActions designationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _designationActions = designationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateDesignationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.designation?? throw new ArgumentNullException(nameof(request.designation));
            var designation = _mapper.Map<DesignationModel>(dto);

            await _designationActions.ExecuteAllActionsAsync(designation, "DesignationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(designation, "DesignationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(designation.Designationcode) && designation.Designationcode.Length > 30)
                throw new InvalidOperationException("Designation Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(designation.Designationtitle) && designation.Designationtitle.Length > 120)
                throw new InvalidOperationException("Designation / Academic Rank length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(designation.Category) && designation.Category.Length > 40)
                throw new InvalidOperationException("Cadre (Teaching / Non-Teaching / Governance) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(designation, "Designation", 5);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateDesignationForm(designation);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            designation.ID = result.Id;

            List<string> reportNames = await _designationActions.ExecuteAllActionsAsync(designation, "DesignationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(5, "Designation", result.Id.ToString()!, designation.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("Designation", result.Id.ToString()!, designation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
