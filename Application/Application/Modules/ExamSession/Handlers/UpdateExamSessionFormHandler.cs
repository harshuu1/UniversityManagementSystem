using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ExamSession;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ExamSession;
using Application.Modules.ExamSession.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ExamSession.Handlers
{
    public class UpdateExamSessionFormCommandHandler : IRequestHandler<UpdateExamSessionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IExamSession _context;
        private readonly ExamSessionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ExamSessionActions _examsessionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateExamSessionFormCommandHandler(
            IExamSession context, ExamSessionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ExamSessionActions examsessionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _examsessionActions = examsessionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamSessionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.examsession?? throw new ArgumentNullException(nameof(request.examsession));
            var examsession = _mapper.Map<ExamSessionModel>(dto);
                if (examsession.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ExamSession", examsession.ID.ToString()!);

            await _examsessionActions.ExecuteAllActionsAsync(examsession, "ExamSessionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(examsession, "ExamSessionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(examsession.Examsessioncode) && examsession.Examsessioncode.Length > 40) throw new InvalidOperationException("Exam Cycle Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(examsession.Examtitle) && examsession.Examtitle.Length > 150) throw new InvalidOperationException("Examination Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(examsession.Examtype) && examsession.Examtype.Length > 40) throw new InvalidOperationException("Type (EndSemester / Practical / Supplementary / Entrance) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(examsession.Examstatus) && examsession.Examstatus.Length > 40) throw new InvalidOperationException("Status (Scheduled / Ongoing / Evaluation / Published) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetExamSessionById(examsession.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(examsession, existingForPerms, "ExamSession", 26);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateExamSessionForm(examsession);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _examsessionActions.ExecuteAllActionsAsync(examsession, "ExamSessionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ExamSession", result.Id.ToString()!, existingForPerms, examsession, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
