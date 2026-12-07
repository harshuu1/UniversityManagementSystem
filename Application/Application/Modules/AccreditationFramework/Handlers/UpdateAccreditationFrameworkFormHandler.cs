using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AccreditationFramework;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.AccreditationFramework;
using Application.Modules.AccreditationFramework.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.AccreditationFramework.Handlers
{
    public class UpdateAccreditationFrameworkFormCommandHandler : IRequestHandler<UpdateAccreditationFrameworkFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAccreditationFramework _context;
        private readonly AccreditationFrameworkRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AccreditationFrameworkActions _accreditationframeworkActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateAccreditationFrameworkFormCommandHandler(
            IAccreditationFramework context, AccreditationFrameworkRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AccreditationFrameworkActions accreditationframeworkActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _accreditationframeworkActions = accreditationframeworkActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAccreditationFrameworkFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.accreditationframework?? throw new ArgumentNullException(nameof(request.accreditationframework));
            var accreditationframework = _mapper.Map<AccreditationFrameworkModel>(dto);
                if (accreditationframework.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("AccreditationFramework", accreditationframework.ID.ToString()!);

            await _accreditationframeworkActions.ExecuteAllActionsAsync(accreditationframework, "AccreditationFrameworkForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(accreditationframework, "AccreditationFrameworkForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (accreditationframework.Maxscorescale > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Total Weightage Points.");
            if (!string.IsNullOrWhiteSpace(accreditationframework.Frameworkcode) && accreditationframework.Frameworkcode.Length > 30) throw new InvalidOperationException("Framework Code (NAAC-2026 / NBA-TIER1) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(accreditationframework.Frameworkname) && accreditationframework.Frameworkname.Length > 140) throw new InvalidOperationException("Framework (NAAC / NBA / NIRF / AISHE / UGC) length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(accreditationframework.Versionyear) && accreditationframework.Versionyear.Length > 20) throw new InvalidOperationException("Manual Version Year length exceeded. Maximum allowed is 20 characters.");

            var existingForPerms = await _context.GetAccreditationFrameworkById(accreditationframework.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(accreditationframework, existingForPerms, "AccreditationFramework", 13);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateAccreditationFrameworkForm(accreditationframework);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _accreditationframeworkActions.ExecuteAllActionsAsync(accreditationframework, "AccreditationFrameworkForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("AccreditationFramework", result.Id.ToString()!, existingForPerms, accreditationframework, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
