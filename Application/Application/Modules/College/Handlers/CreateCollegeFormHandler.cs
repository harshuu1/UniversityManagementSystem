using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.College;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.College.Commands;
using AutoMapper;
using Entities.Models.College;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.College.Handlers
{
    public class CreateCollegeFormCommandHandler : IRequestHandler<CreateCollegeFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICollege _context;
        private readonly CollegeRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CollegeActions _collegeActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateCollegeFormCommandHandler(
            ICollege context, CollegeRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CollegeActions collegeActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _collegeActions = collegeActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateCollegeFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.college?? throw new ArgumentNullException(nameof(request.college));
            var college = _mapper.Map<CollegeModel>(dto);

            await _collegeActions.ExecuteAllActionsAsync(college, "CollegeForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(college, "CollegeForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(college.Collegecode) && college.Collegecode.Length > 30)
                throw new InvalidOperationException("College / Institute Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(college.Collegename) && college.Collegename.Length > 160)
                throw new InvalidOperationException("College / School Name length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(college.Principalname) && college.Principalname.Length > 120)
                throw new InvalidOperationException("Principal / Dean length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(college.Collegetype) && college.Collegetype.Length > 60)
                throw new InvalidOperationException("Type (Engineering / Medical / Management / Arts & Science) length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(college.Aicteornmccode) && college.Aicteornmccode.Length > 60)
                throw new InvalidOperationException("AICTE / NMC / Regulatory Code length exceeded. Maximum allowed is 60 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(college, "College", 3);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateCollegeForm(college);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            college.ID = result.Id;

            List<string> reportNames = await _collegeActions.ExecuteAllActionsAsync(college, "CollegeForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(3, "College", result.Id.ToString()!, college.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("College", result.Id.ToString()!, college, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
