using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ScholarshipScheme;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ScholarshipScheme.Commands;
using AutoMapper;
using Entities.Models.ScholarshipScheme;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class CreateScholarshipSchemeFormCommandHandler : IRequestHandler<CreateScholarshipSchemeFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IScholarshipScheme _context;
        private readonly ScholarshipSchemeRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ScholarshipSchemeActions _scholarshipschemeActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateScholarshipSchemeFormCommandHandler(
            IScholarshipScheme context, ScholarshipSchemeRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ScholarshipSchemeActions scholarshipschemeActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _scholarshipschemeActions = scholarshipschemeActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateScholarshipSchemeFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.scholarshipscheme?? throw new ArgumentNullException(nameof(request.scholarshipscheme));
            var scholarshipscheme = _mapper.Map<ScholarshipSchemeModel>(dto);

            await _scholarshipschemeActions.ExecuteAllActionsAsync(scholarshipscheme, "ScholarshipSchemeForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(scholarshipscheme, "ScholarshipSchemeForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (scholarshipscheme.Mincgparequired > 99.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Minimum CGPA / Merit Cutoff.");
            if (scholarshipscheme.Maxwaiverpercent > 999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Tuition Waiver (%).");
            if (!string.IsNullOrWhiteSpace(scholarshipscheme.Schemecode) && scholarshipscheme.Schemecode.Length > 30)
                throw new InvalidOperationException("Scholarship Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(scholarshipscheme.Schemename) && scholarshipscheme.Schemename.Length > 150)
                throw new InvalidOperationException("Scholarship / Financial Aid Scheme length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(scholarshipscheme.Eligibilitytype) && scholarshipscheme.Eligibilitytype.Length > 50)
                throw new InvalidOperationException("Basis (Merit / Means / Sports / GovtQuota) length exceeded. Maximum allowed is 50 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(scholarshipscheme, "ScholarshipScheme", 12);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateScholarshipSchemeForm(scholarshipscheme);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            scholarshipscheme.ID = result.Id;

            List<string> reportNames = await _scholarshipschemeActions.ExecuteAllActionsAsync(scholarshipscheme, "ScholarshipSchemeForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(12, "ScholarshipScheme", result.Id.ToString()!, scholarshipscheme.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ScholarshipScheme", result.Id.ToString()!, scholarshipscheme, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
