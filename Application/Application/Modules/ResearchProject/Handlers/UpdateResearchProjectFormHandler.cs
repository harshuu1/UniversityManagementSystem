using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ResearchProject;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ResearchProject;
using Application.Modules.ResearchProject.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ResearchProject.Handlers
{
    public class UpdateResearchProjectFormCommandHandler : IRequestHandler<UpdateResearchProjectFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IResearchProject _context;
        private readonly ResearchProjectRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ResearchProjectActions _researchprojectActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateResearchProjectFormCommandHandler(
            IResearchProject context, ResearchProjectRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ResearchProjectActions researchprojectActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _researchprojectActions = researchprojectActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateResearchProjectFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.researchproject?? throw new ArgumentNullException(nameof(request.researchproject));
            var researchproject = _mapper.Map<ResearchProjectModel>(dto);
                if (researchproject.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ResearchProject", researchproject.ID.ToString()!);

            await _researchprojectActions.ExecuteAllActionsAsync(researchproject, "ResearchProjectForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(researchproject, "ResearchProjectForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(researchproject.Grantcode) && researchproject.Grantcode.Length > 40) throw new InvalidOperationException("Grant / Project ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(researchproject.Projecttitle) && researchproject.Projecttitle.Length > 160) throw new InvalidOperationException("Research Project Title length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(researchproject.Fundingagency) && researchproject.Fundingagency.Length > 120) throw new InvalidOperationException("Funding Agency (DST / AICTE / ICMR / Industry) length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(researchproject.Workflowstatus) && researchproject.Workflowstatus.Length > 40) throw new InvalidOperationException("Stage (Proposal / DeanReview / FinanceSanctioned / ActiveLocked) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetResearchProjectById(researchproject.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(researchproject, existingForPerms, "ResearchProject", 47);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateResearchProjectForm(researchproject);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _researchprojectActions.ExecuteAllActionsAsync(researchproject, "ResearchProjectForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ResearchProject", result.Id.ToString()!, existingForPerms, researchproject, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
