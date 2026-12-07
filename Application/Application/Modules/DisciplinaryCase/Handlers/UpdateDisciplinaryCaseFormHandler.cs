using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.DisciplinaryCase;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.DisciplinaryCase;
using Application.Modules.DisciplinaryCase.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.DisciplinaryCase.Handlers
{
    public class UpdateDisciplinaryCaseFormCommandHandler : IRequestHandler<UpdateDisciplinaryCaseFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IDisciplinaryCase _context;
        private readonly DisciplinaryCaseRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DisciplinaryCaseActions _disciplinarycaseActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateDisciplinaryCaseFormCommandHandler(
            IDisciplinaryCase context, DisciplinaryCaseRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,DisciplinaryCaseActions disciplinarycaseActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _disciplinarycaseActions = disciplinarycaseActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateDisciplinaryCaseFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.disciplinarycase?? throw new ArgumentNullException(nameof(request.disciplinarycase));
            var disciplinarycase = _mapper.Map<DisciplinaryCaseModel>(dto);
                if (disciplinarycase.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("DisciplinaryCase", disciplinarycase.ID.ToString()!);

            await _disciplinarycaseActions.ExecuteAllActionsAsync(disciplinarycase, "DisciplinaryCaseForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(disciplinarycase, "DisciplinaryCaseForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(disciplinarycase.Casenumber) && disciplinarycase.Casenumber.Length > 40) throw new InvalidOperationException("Case File No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(disciplinarycase.Committeedecision) && disciplinarycase.Committeedecision.Length > 200) throw new InvalidOperationException("Hearing Decision length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(disciplinarycase.Casestatus) && disciplinarycase.Casestatus.Length > 30) throw new InvalidOperationException("Status (Open / HearingScheduled / Closed) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetDisciplinaryCaseById(disciplinarycase.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(disciplinarycase, existingForPerms, "DisciplinaryCase", 54);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateDisciplinaryCaseForm(disciplinarycase);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _disciplinarycaseActions.ExecuteAllActionsAsync(disciplinarycase, "DisciplinaryCaseForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("DisciplinaryCase", result.Id.ToString()!, existingForPerms, disciplinarycase, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
