using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.IqacCriterion;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.IqacCriterion;
using Application.Modules.IqacCriterion.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.IqacCriterion.Handlers
{
    public class UpdateIqacCriterionFormCommandHandler : IRequestHandler<UpdateIqacCriterionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IIqacCriterion _context;
        private readonly IqacCriterionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IqacCriterionActions _iqaccriterionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateIqacCriterionFormCommandHandler(
            IIqacCriterion context, IqacCriterionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,IqacCriterionActions iqaccriterionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _iqaccriterionActions = iqaccriterionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateIqacCriterionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.iqaccriterion?? throw new ArgumentNullException(nameof(request.iqaccriterion));
            var iqaccriterion = _mapper.Map<IqacCriterionModel>(dto);
                if (iqaccriterion.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("IqacCriterion", iqaccriterion.ID.ToString()!);

            await _iqaccriterionActions.ExecuteAllActionsAsync(iqaccriterion, "IqacCriterionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(iqaccriterion, "IqacCriterionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (iqaccriterion.Maxweightage > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Max Marks / Weightage.");
            if (!string.IsNullOrWhiteSpace(iqaccriterion.Criterioncode) && iqaccriterion.Criterioncode.Length > 30) throw new InvalidOperationException("Criterion / Metric Code (e.g. C1.1.1) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(iqaccriterion.Criteriontitle) && iqaccriterion.Criteriontitle.Length > 160) throw new InvalidOperationException("Key Indicator / Metric Title length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(iqaccriterion.Criteriontype) && iqaccriterion.Criteriontype.Length > 30) throw new InvalidOperationException("Nature (Quantitative / Qualitative) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetIqacCriterionById(iqaccriterion.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(iqaccriterion, existingForPerms, "IqacCriterion", 45);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateIqacCriterionForm(iqaccriterion);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _iqaccriterionActions.ExecuteAllActionsAsync(iqaccriterion, "IqacCriterionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("IqacCriterion", result.Id.ToString()!, existingForPerms, iqaccriterion, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
