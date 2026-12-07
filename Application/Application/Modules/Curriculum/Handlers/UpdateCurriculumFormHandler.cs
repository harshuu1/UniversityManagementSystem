using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.Curriculum;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.Curriculum;
using Application.Modules.Curriculum.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.Curriculum.Handlers
{
    public class UpdateCurriculumFormCommandHandler : IRequestHandler<UpdateCurriculumFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICurriculum _context;
        private readonly CurriculumRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CurriculumActions _curriculumActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateCurriculumFormCommandHandler(
            ICurriculum context, CurriculumRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CurriculumActions curriculumActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _curriculumActions = curriculumActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCurriculumFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.curriculum?? throw new ArgumentNullException(nameof(request.curriculum));
            var curriculum = _mapper.Map<CurriculumModel>(dto);
                if (curriculum.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("Curriculum", curriculum.ID.ToString()!);

            await _curriculumActions.ExecuteAllActionsAsync(curriculum, "CurriculumForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(curriculum, "CurriculumForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(curriculum.Curriculumcode) && curriculum.Curriculumcode.Length > 40) throw new InvalidOperationException("Regulation / Curriculum Version Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(curriculum.Curriculumtitle) && curriculum.Curriculumtitle.Length > 150) throw new InvalidOperationException("Curriculum Title (e.g. B.Tech CSE NEP-2025 vs 2027) length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(curriculum.Applicablecohortfrom) && curriculum.Applicablecohortfrom.Length > 30) throw new InvalidOperationException("Applicable Admission Batch (e.g. 2025-2026) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(curriculum.Versionnumber) && curriculum.Versionnumber.Length > 20) throw new InvalidOperationException("Version length exceeded. Maximum allowed is 20 characters.");

            var existingForPerms = await _context.GetCurriculumById(curriculum.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(curriculum, existingForPerms, "Curriculum", 21);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateCurriculumForm(curriculum);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _curriculumActions.ExecuteAllActionsAsync(curriculum, "CurriculumForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("Curriculum", result.Id.ToString()!, existingForPerms, curriculum, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
