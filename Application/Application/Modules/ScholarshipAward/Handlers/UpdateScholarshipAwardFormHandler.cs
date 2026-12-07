using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ScholarshipAward;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ScholarshipAward;
using Application.Modules.ScholarshipAward.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ScholarshipAward.Handlers
{
    public class UpdateScholarshipAwardFormCommandHandler : IRequestHandler<UpdateScholarshipAwardFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IScholarshipAward _context;
        private readonly ScholarshipAwardRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ScholarshipAwardActions _scholarshipawardActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateScholarshipAwardFormCommandHandler(
            IScholarshipAward context, ScholarshipAwardRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ScholarshipAwardActions scholarshipawardActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _scholarshipawardActions = scholarshipawardActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateScholarshipAwardFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.scholarshipaward?? throw new ArgumentNullException(nameof(request.scholarshipaward));
            var scholarshipaward = _mapper.Map<ScholarshipAwardModel>(dto);
                if (scholarshipaward.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ScholarshipAward", scholarshipaward.ID.ToString()!);

            await _scholarshipawardActions.ExecuteAllActionsAsync(scholarshipaward, "ScholarshipAwardForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(scholarshipaward, "ScholarshipAwardForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(scholarshipaward.Awardcode) && scholarshipaward.Awardcode.Length > 40) throw new InvalidOperationException("Scholarship Grant ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(scholarshipaward.Approvalstatus) && scholarshipaward.Approvalstatus.Length > 30) throw new InvalidOperationException("Status (Applied / Approved / Disbursed) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetScholarshipAwardById(scholarshipaward.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(scholarshipaward, existingForPerms, "ScholarshipAward", 35);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateScholarshipAwardForm(scholarshipaward);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _scholarshipawardActions.ExecuteAllActionsAsync(scholarshipaward, "ScholarshipAwardForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ScholarshipAward", result.Id.ToString()!, existingForPerms, scholarshipaward, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
