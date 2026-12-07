using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ClassTimetable;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ClassTimetable.Commands;
using AutoMapper;
using Entities.Models.ClassTimetable;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class CreateClassTimetableFormCommandHandler : IRequestHandler<CreateClassTimetableFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IClassTimetable _context;
        private readonly ClassTimetableRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ClassTimetableActions _classtimetableActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateClassTimetableFormCommandHandler(
            IClassTimetable context, ClassTimetableRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ClassTimetableActions classtimetableActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _classtimetableActions = classtimetableActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateClassTimetableFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.classtimetable?? throw new ArgumentNullException(nameof(request.classtimetable));
            var classtimetable = _mapper.Map<ClassTimetableModel>(dto);

            await _classtimetableActions.ExecuteAllActionsAsync(classtimetable, "ClassTimetableForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(classtimetable, "ClassTimetableForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(classtimetable.Slotcode) && classtimetable.Slotcode.Length > 40)
                throw new InvalidOperationException("Timetable Slot Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(classtimetable.Dayofweek) && classtimetable.Dayofweek.Length > 20)
                throw new InvalidOperationException("Day (Monday..Saturday) length exceeded. Maximum allowed is 20 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(classtimetable, "ClassTimetable", 24);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateClassTimetableForm(classtimetable);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            classtimetable.ID = result.Id;

            List<string> reportNames = await _classtimetableActions.ExecuteAllActionsAsync(classtimetable, "ClassTimetableForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(24, "ClassTimetable", result.Id.ToString()!, classtimetable.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ClassTimetable", result.Id.ToString()!, classtimetable, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
