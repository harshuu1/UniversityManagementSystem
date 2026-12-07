using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AccreditationFramework;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AccreditationFramework.Commands;
using AutoMapper;
using Entities.Models.AccreditationFramework;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class CreateAccreditationFrameworkFormCommandHandler : IRequestHandler<CreateAccreditationFrameworkFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAccreditationFramework _context;
        private readonly AccreditationFrameworkRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AccreditationFrameworkActions _accreditationframeworkActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateAccreditationFrameworkFormCommandHandler(
            IAccreditationFramework context, AccreditationFrameworkRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AccreditationFrameworkActions accreditationframeworkActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _accreditationframeworkActions = accreditationframeworkActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateAccreditationFrameworkFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.accreditationframework?? throw new ArgumentNullException(nameof(request.accreditationframework));
            var accreditationframework = _mapper.Map<AccreditationFrameworkModel>(dto);

            await _accreditationframeworkActions.ExecuteAllActionsAsync(accreditationframework, "AccreditationFrameworkForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(accreditationframework, "AccreditationFrameworkForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (accreditationframework.Maxscorescale > 9999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Total Weightage Points.");
            if (!string.IsNullOrWhiteSpace(accreditationframework.Frameworkcode) && accreditationframework.Frameworkcode.Length > 30)
                throw new InvalidOperationException("Framework Code (NAAC-2026 / NBA-TIER1) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(accreditationframework.Frameworkname) && accreditationframework.Frameworkname.Length > 140)
                throw new InvalidOperationException("Framework (NAAC / NBA / NIRF / AISHE / UGC) length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(accreditationframework.Versionyear) && accreditationframework.Versionyear.Length > 20)
                throw new InvalidOperationException("Manual Version Year length exceeded. Maximum allowed is 20 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(accreditationframework, "AccreditationFramework", 13);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAccreditationFrameworkForm(accreditationframework);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            accreditationframework.ID = result.Id;

            List<string> reportNames = await _accreditationframeworkActions.ExecuteAllActionsAsync(accreditationframework, "AccreditationFrameworkForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(13, "AccreditationFramework", result.Id.ToString()!, accreditationframework.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AccreditationFramework", result.Id.ToString()!, accreditationframework, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
