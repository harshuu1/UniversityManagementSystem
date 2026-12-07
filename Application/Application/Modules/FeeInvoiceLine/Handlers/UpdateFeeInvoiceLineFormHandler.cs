using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FeeInvoiceLine;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FeeInvoiceLine;
using Application.Modules.FeeInvoiceLine.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FeeInvoiceLine.Handlers
{
    public class UpdateFeeInvoiceLineFormCommandHandler : IRequestHandler<UpdateFeeInvoiceLineFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFeeInvoiceLine _context;
        private readonly FeeInvoiceLineRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FeeInvoiceLineActions _feeinvoicelineActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateFeeInvoiceLineFormCommandHandler(
            IFeeInvoiceLine context, FeeInvoiceLineRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FeeInvoiceLineActions feeinvoicelineActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _feeinvoicelineActions = feeinvoicelineActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeInvoiceLineFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.feeinvoiceline?? throw new ArgumentNullException(nameof(request.feeinvoiceline));
            var feeinvoiceline = _mapper.Map<FeeInvoiceLineModel>(dto);
                if (feeinvoiceline.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FeeInvoiceLine", feeinvoiceline.ID.ToString()!);

            await _feeinvoicelineActions.ExecuteAllActionsAsync(feeinvoiceline, "FeeInvoiceLineForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(feeinvoiceline, "FeeInvoiceLineForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (feeinvoiceline.Quantity > 999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Qty / Semesters.");
            if (!string.IsNullOrWhiteSpace(feeinvoiceline.Linecode) && feeinvoiceline.Linecode.Length > 30) throw new InvalidOperationException("Line Item Code length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetFeeInvoiceLineById(feeinvoiceline.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(feeinvoiceline, existingForPerms, "FeeInvoiceLine", 33);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(feeinvoiceline, "LineTotal", "Quantity * UnitFee - DiscountAmount", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFeeInvoiceLineForm(feeinvoiceline);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _feeinvoicelineActions.ExecuteAllActionsAsync(feeinvoiceline, "FeeInvoiceLineForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FeeInvoiceLine", result.Id.ToString()!, existingForPerms, feeinvoiceline, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
