using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ExamMarksEntry;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ExamMarksEntry;
using Application.Modules.ExamMarksEntry.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class UpdateExamMarksEntryFormCommandHandler : IRequestHandler<UpdateExamMarksEntryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IExamMarksEntry _context;
        private readonly ExamMarksEntryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ExamMarksEntryActions _exammarksentryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateExamMarksEntryFormCommandHandler(
            IExamMarksEntry context, ExamMarksEntryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ExamMarksEntryActions exammarksentryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _exammarksentryActions = exammarksentryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamMarksEntryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.exammarksentry?? throw new ArgumentNullException(nameof(request.exammarksentry));
            var exammarksentry = _mapper.Map<ExamMarksEntryModel>(dto);
                if (exammarksentry.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ExamMarksEntry", exammarksentry.ID.ToString()!);

            await _exammarksentryActions.ExecuteAllActionsAsync(exammarksentry, "ExamMarksEntryForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(exammarksentry, "ExamMarksEntryForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (exammarksentry.Internalmarks > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Internal Marks (Max 40).");
            if (exammarksentry.Practicalmarks > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Practical Marks.");
            if (exammarksentry.Externalmarks > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for External Exam Marks (Max 60).");
            if (exammarksentry.Moderationgracemarks > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Moderation / Grace Marks.");
            if (exammarksentry.Totalmarks > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Total Marks (Auto Formula).");
            if (!string.IsNullOrWhiteSpace(exammarksentry.Entrycode) && exammarksentry.Entrycode.Length > 40) throw new InvalidOperationException("Marks Sheet Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(exammarksentry.Gradeawarded) && exammarksentry.Gradeawarded.Length > 10) throw new InvalidOperationException("Grade length exceeded. Maximum allowed is 10 characters.");

            var existingForPerms = await _context.GetExamMarksEntryById(exammarksentry.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(exammarksentry, existingForPerms, "ExamMarksEntry", 28);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(exammarksentry, "TotalMarks", "InternalMarks + PracticalMarks + ExternalMarks + ModerationGraceMarks", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateExamMarksEntryForm(exammarksentry);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _exammarksentryActions.ExecuteAllActionsAsync(exammarksentry, "ExamMarksEntryForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ExamMarksEntry", result.Id.ToString()!, existingForPerms, exammarksentry, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
