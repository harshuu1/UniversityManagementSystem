using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ClassTimetable;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ClassTimetable;
using Application.Modules.ClassTimetable.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ClassTimetable.Handlers
{
    public class UpdateClassTimetableFormCommandHandler : IRequestHandler<UpdateClassTimetableFormCommand, CreationResponseModel<Int32>>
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

        public UpdateClassTimetableFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateClassTimetableFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.classtimetable?? throw new ArgumentNullException(nameof(request.classtimetable));
            var classtimetable = _mapper.Map<ClassTimetableModel>(dto);
                if (classtimetable.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ClassTimetable", classtimetable.ID.ToString()!);

            await _classtimetableActions.ExecuteAllActionsAsync(classtimetable, "ClassTimetableForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(classtimetable, "ClassTimetableForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(classtimetable.Slotcode) && classtimetable.Slotcode.Length > 40) throw new InvalidOperationException("Timetable Slot Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(classtimetable.Dayofweek) && classtimetable.Dayofweek.Length > 20) throw new InvalidOperationException("Day (Monday..Saturday) length exceeded. Maximum allowed is 20 characters.");

            var existingForPerms = await _context.GetClassTimetableById(classtimetable.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(classtimetable, existingForPerms, "ClassTimetable", 24);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateClassTimetableForm(classtimetable);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _classtimetableActions.ExecuteAllActionsAsync(classtimetable, "ClassTimetableForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ClassTimetable", result.Id.ToString()!, existingForPerms, classtimetable, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
