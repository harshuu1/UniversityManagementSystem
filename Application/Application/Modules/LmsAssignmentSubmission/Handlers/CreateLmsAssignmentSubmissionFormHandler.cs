using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.LmsAssignmentSubmission;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.LmsAssignmentSubmission.Commands;
using AutoMapper;
using Entities.Models.LmsAssignmentSubmission;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class CreateLmsAssignmentSubmissionFormCommandHandler : IRequestHandler<CreateLmsAssignmentSubmissionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ILmsAssignmentSubmission _context;
        private readonly LmsAssignmentSubmissionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LmsAssignmentSubmissionActions _lmsassignmentsubmissionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateLmsAssignmentSubmissionFormCommandHandler(
            ILmsAssignmentSubmission context, LmsAssignmentSubmissionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,LmsAssignmentSubmissionActions lmsassignmentsubmissionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _lmsassignmentsubmissionActions = lmsassignmentsubmissionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateLmsAssignmentSubmissionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.lmsassignmentsubmission?? throw new ArgumentNullException(nameof(request.lmsassignmentsubmission));
            var lmsassignmentsubmission = _mapper.Map<LmsAssignmentSubmissionModel>(dto);

            await _lmsassignmentsubmissionActions.ExecuteAllActionsAsync(lmsassignmentsubmission, "LmsAssignmentSubmissionForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(lmsassignmentsubmission, "LmsAssignmentSubmissionForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (lmsassignmentsubmission.Marksawarded > 9999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Evaluated Score.");
            if (!string.IsNullOrWhiteSpace(lmsassignmentsubmission.Submissionref) && lmsassignmentsubmission.Submissionref.Length > 40)
                throw new InvalidOperationException("Submission Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(lmsassignmentsubmission.Evaluationstatus) && lmsassignmentsubmission.Evaluationstatus.Length > 30)
                throw new InvalidOperationException("Status (Submitted / Evaluated) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(lmsassignmentsubmission, "LmsAssignmentSubmission", 50);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateLmsAssignmentSubmissionForm(lmsassignmentsubmission);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            lmsassignmentsubmission.ID = result.Id;

            List<string> reportNames = await _lmsassignmentsubmissionActions.ExecuteAllActionsAsync(lmsassignmentsubmission, "LmsAssignmentSubmissionForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(50, "LmsAssignmentSubmission", result.Id.ToString()!, lmsassignmentsubmission.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("LmsAssignmentSubmission", result.Id.ToString()!, lmsassignmentsubmission, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
