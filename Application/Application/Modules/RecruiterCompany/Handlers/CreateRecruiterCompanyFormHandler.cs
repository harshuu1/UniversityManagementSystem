using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RecruiterCompany;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.RecruiterCompany.Commands;
using AutoMapper;
using Entities.Models.RecruiterCompany;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class CreateRecruiterCompanyFormCommandHandler : IRequestHandler<CreateRecruiterCompanyFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IRecruiterCompany _context;
        private readonly RecruiterCompanyRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly RecruiterCompanyActions _recruitercompanyActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateRecruiterCompanyFormCommandHandler(
            IRecruiterCompany context, RecruiterCompanyRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,RecruiterCompanyActions recruitercompanyActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _recruitercompanyActions = recruitercompanyActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateRecruiterCompanyFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.recruitercompany?? throw new ArgumentNullException(nameof(request.recruitercompany));
            var recruitercompany = _mapper.Map<RecruiterCompanyModel>(dto);

            await _recruitercompanyActions.ExecuteAllActionsAsync(recruitercompany, "RecruiterCompanyForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(recruitercompany, "RecruiterCompanyForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(recruitercompany.Companycode) && recruitercompany.Companycode.Length > 30)
                throw new InvalidOperationException("Recruiter ID length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(recruitercompany.Companyname) && recruitercompany.Companyname.Length > 150)
                throw new InvalidOperationException("Recruiting Company Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(recruitercompany.Industrysector) && recruitercompany.Industrysector.Length > 80)
                throw new InvalidOperationException("Industry Sector (IT / Core Engineering / Consulting / Healthcare) length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(recruitercompany.Hrcontactname) && recruitercompany.Hrcontactname.Length > 100)
                throw new InvalidOperationException("HR Contact Person length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(recruitercompany.Hremail) && recruitercompany.Hremail.Length > 120)
                throw new InvalidOperationException("HR Email length exceeded. Maximum allowed is 120 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(recruitercompany, "RecruiterCompany", 14);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateRecruiterCompanyForm(recruitercompany);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            recruitercompany.ID = result.Id;

            List<string> reportNames = await _recruitercompanyActions.ExecuteAllActionsAsync(recruitercompany, "RecruiterCompanyForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(14, "RecruiterCompany", result.Id.ToString()!, recruitercompany.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("RecruiterCompany", result.Id.ToString()!, recruitercompany, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
