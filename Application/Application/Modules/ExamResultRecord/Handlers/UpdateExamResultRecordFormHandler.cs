using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ExamResultRecord;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ExamResultRecord;
using Application.Modules.ExamResultRecord.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ExamResultRecord.Handlers
{
    public class UpdateExamResultRecordFormCommandHandler : IRequestHandler<UpdateExamResultRecordFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IExamResultRecord _context;
        private readonly ExamResultRecordRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ExamResultRecordActions _examresultrecordActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateExamResultRecordFormCommandHandler(
            IExamResultRecord context, ExamResultRecordRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ExamResultRecordActions examresultrecordActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _examresultrecordActions = examresultrecordActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamResultRecordFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.examresultrecord?? throw new ArgumentNullException(nameof(request.examresultrecord));
            var examresultrecord = _mapper.Map<ExamResultRecordModel>(dto);
                if (examresultrecord.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ExamResultRecord", examresultrecord.ID.ToString()!);

            await _examresultrecordActions.ExecuteAllActionsAsync(examresultrecord, "ExamResultRecordForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(examresultrecord, "ExamResultRecordForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (examresultrecord.Totalcredits > 9999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Semester Credits.");
            if (examresultrecord.Semestersgpa > 99.99m) throw new InvalidOperationException("Please enter a valid allowed range for SGPA.");
            if (examresultrecord.Cumulativecgpa > 99.99m) throw new InvalidOperationException("Please enter a valid allowed range for CGPA.");
            if (!string.IsNullOrWhiteSpace(examresultrecord.Resultrefno) && examresultrecord.Resultrefno.Length > 40) throw new InvalidOperationException("Result Ledger Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(examresultrecord.Resultoutcome) && examresultrecord.Resultoutcome.Length > 30) throw new InvalidOperationException("Outcome (Pass / PromotedWithBacklog / Fail) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(examresultrecord.Workflowstatus) && examresultrecord.Workflowstatus.Length > 40) throw new InvalidOperationException("Publication Stage (Draft / Moderated / ControllerApproved / PublishedLocked) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetExamResultRecordById(examresultrecord.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(examresultrecord, existingForPerms, "ExamResultRecord", 29);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateExamResultRecordForm(examresultrecord);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _examresultrecordActions.ExecuteAllActionsAsync(examresultrecord, "ExamResultRecordForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ExamResultRecord", result.Id.ToString()!, existingForPerms, examresultrecord, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
