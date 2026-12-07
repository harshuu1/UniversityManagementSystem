using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.LmsAssignmentSubmission;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.LmsAssignmentSubmission;
using Application.Modules.LmsAssignmentSubmission.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class UpdateLmsAssignmentSubmissionFormCommandHandler : IRequestHandler<UpdateLmsAssignmentSubmissionFormCommand, CreationResponseModel<Int32>>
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

        public UpdateLmsAssignmentSubmissionFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLmsAssignmentSubmissionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.lmsassignmentsubmission?? throw new ArgumentNullException(nameof(request.lmsassignmentsubmission));
            var lmsassignmentsubmission = _mapper.Map<LmsAssignmentSubmissionModel>(dto);
                if (lmsassignmentsubmission.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("LmsAssignmentSubmission", lmsassignmentsubmission.ID.ToString()!);

            await _lmsassignmentsubmissionActions.ExecuteAllActionsAsync(lmsassignmentsubmission, "LmsAssignmentSubmissionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(lmsassignmentsubmission, "LmsAssignmentSubmissionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (lmsassignmentsubmission.Marksawarded > 9999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Evaluated Score.");
            if (!string.IsNullOrWhiteSpace(lmsassignmentsubmission.Submissionref) && lmsassignmentsubmission.Submissionref.Length > 40) throw new InvalidOperationException("Submission Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(lmsassignmentsubmission.Evaluationstatus) && lmsassignmentsubmission.Evaluationstatus.Length > 30) throw new InvalidOperationException("Status (Submitted / Evaluated) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetLmsAssignmentSubmissionById(lmsassignmentsubmission.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(lmsassignmentsubmission, existingForPerms, "LmsAssignmentSubmission", 50);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateLmsAssignmentSubmissionForm(lmsassignmentsubmission);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _lmsassignmentsubmissionActions.ExecuteAllActionsAsync(lmsassignmentsubmission, "LmsAssignmentSubmissionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("LmsAssignmentSubmission", result.Id.ToString()!, existingForPerms, lmsassignmentsubmission, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
