using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ExamSession;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ExamSession.Commands;
using AutoMapper;
using Entities.Models.ExamSession;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ExamSession.Handlers
{
    public class CreateExamSessionFormCommandHandler : IRequestHandler<CreateExamSessionFormCommand, CreationResponseModel<Int32>>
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

        public CreateExamSessionFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateExamSessionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.examsession?? throw new ArgumentNullException(nameof(request.examsession));
            var examsession = _mapper.Map<ExamSessionModel>(dto);

            await _examsessionActions.ExecuteAllActionsAsync(examsession, "ExamSessionForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(examsession, "ExamSessionForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(examsession.Examsessioncode) && examsession.Examsessioncode.Length > 40)
                throw new InvalidOperationException("Exam Cycle Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(examsession.Examtitle) && examsession.Examtitle.Length > 150)
                throw new InvalidOperationException("Examination Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(examsession.Examtype) && examsession.Examtype.Length > 40)
                throw new InvalidOperationException("Type (EndSemester / Practical / Supplementary / Entrance) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(examsession.Examstatus) && examsession.Examstatus.Length > 40)
                throw new InvalidOperationException("Status (Scheduled / Ongoing / Evaluation / Published) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(examsession, "ExamSession", 26);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateExamSessionForm(examsession);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            examsession.ID = result.Id;

            List<string> reportNames = await _examsessionActions.ExecuteAllActionsAsync(examsession, "ExamSessionForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(26, "ExamSession", result.Id.ToString()!, examsession.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ExamSession", result.Id.ToString()!, examsession, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
