using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FeeHead;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FeeHead;
using Application.Modules.FeeHead.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FeeHead.Handlers
{
    public class UpdateFeeHeadFormCommandHandler : IRequestHandler<UpdateFeeHeadFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFeeHead _context;
        private readonly FeeHeadRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FeeHeadActions _feeheadActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateFeeHeadFormCommandHandler(
            IFeeHead context, FeeHeadRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FeeHeadActions feeheadActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _feeheadActions = feeheadActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeHeadFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.feehead?? throw new ArgumentNullException(nameof(request.feehead));
            var feehead = _mapper.Map<FeeHeadModel>(dto);
                if (feehead.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FeeHead", feehead.ID.ToString()!);

            await _feeheadActions.ExecuteAllActionsAsync(feehead, "FeeHeadForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(feehead, "FeeHeadForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(feehead.Feeheadcode) && feehead.Feeheadcode.Length > 30) throw new InvalidOperationException("Fee Head Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(feehead.Feeheadname) && feehead.Feeheadname.Length > 120) throw new InvalidOperationException("Fee Head Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(feehead.Feecategory) && feehead.Feecategory.Length > 40) throw new InvalidOperationException("Category (Tuition / Exam / Hostel / Transport / Library / Lab) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetFeeHeadById(feehead.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(feehead, existingForPerms, "FeeHead", 11);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFeeHeadForm(feehead);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _feeheadActions.ExecuteAllActionsAsync(feehead, "FeeHeadForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FeeHead", result.Id.ToString()!, existingForPerms, feehead, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
