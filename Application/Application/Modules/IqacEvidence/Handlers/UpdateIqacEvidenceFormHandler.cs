using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.IqacEvidence;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.IqacEvidence;
using Application.Modules.IqacEvidence.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.IqacEvidence.Handlers
{
    public class UpdateIqacEvidenceFormCommandHandler : IRequestHandler<UpdateIqacEvidenceFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IIqacEvidence _context;
        private readonly IqacEvidenceRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IqacEvidenceActions _iqacevidenceActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateIqacEvidenceFormCommandHandler(
            IIqacEvidence context, IqacEvidenceRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,IqacEvidenceActions iqacevidenceActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _iqacevidenceActions = iqacevidenceActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateIqacEvidenceFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.iqacevidence?? throw new ArgumentNullException(nameof(request.iqacevidence));
            var iqacevidence = _mapper.Map<IqacEvidenceModel>(dto);
                if (iqacevidence.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("IqacEvidence", iqacevidence.ID.ToString()!);

            await _iqacevidenceActions.ExecuteAllActionsAsync(iqacevidence, "IqacEvidenceForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(iqacevidence, "IqacEvidenceForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (iqacevidence.Achievedmetricvalue > 99999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Achieved Metric Score / Count.");
            if (!string.IsNullOrWhiteSpace(iqacevidence.Evidencecode) && iqacevidence.Evidencecode.Length > 40) throw new InvalidOperationException("SSR Evidence ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(iqacevidence.Verificationstatus) && iqacevidence.Verificationstatus.Length > 30) throw new InvalidOperationException("IQAC Status (Submitted / Verified / Approved) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetIqacEvidenceById(iqacevidence.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(iqacevidence, existingForPerms, "IqacEvidence", 46);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateIqacEvidenceForm(iqacevidence);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _iqacevidenceActions.ExecuteAllActionsAsync(iqacevidence, "IqacEvidenceForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("IqacEvidence", result.Id.ToString()!, existingForPerms, iqacevidence, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
