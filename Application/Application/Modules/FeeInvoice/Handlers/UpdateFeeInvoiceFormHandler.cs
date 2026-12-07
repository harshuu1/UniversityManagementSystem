using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FeeInvoice;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FeeInvoice;
using Application.Modules.FeeInvoice.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FeeInvoice.Handlers
{
    public class UpdateFeeInvoiceFormCommandHandler : IRequestHandler<UpdateFeeInvoiceFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFeeInvoice _context;
        private readonly FeeInvoiceRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FeeInvoiceActions _feeinvoiceActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateFeeInvoiceFormCommandHandler(
            IFeeInvoice context, FeeInvoiceRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FeeInvoiceActions feeinvoiceActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _feeinvoiceActions = feeinvoiceActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeInvoiceFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.feeinvoice?? throw new ArgumentNullException(nameof(request.feeinvoice));
            var feeinvoice = _mapper.Map<FeeInvoiceModel>(dto);
                if (feeinvoice.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FeeInvoice", feeinvoice.ID.ToString()!);

            await _feeinvoiceActions.ExecuteAllActionsAsync(feeinvoice, "FeeInvoiceForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(feeinvoice, "FeeInvoiceForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(feeinvoice.Invoicenumber) && feeinvoice.Invoicenumber.Length > 40) throw new InvalidOperationException("Fee Invoice No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(feeinvoice.Invoicestatus) && feeinvoice.Invoicestatus.Length > 30) throw new InvalidOperationException("Status (Pending / Partial / Paid / Overdue) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetFeeInvoiceById(feeinvoice.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(feeinvoice, existingForPerms, "FeeInvoice", 32);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(feeinvoice, "NetPayableAmount", "TuitionFee + ExamFee + HostelFee + TransportFee + LateFee - ScholarshipDiscount", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(feeinvoice, "BalanceDue", "NetPayableAmount - AmountPaid", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFeeInvoiceForm(feeinvoice);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _feeinvoiceActions.ExecuteAllActionsAsync(feeinvoice, "FeeInvoiceForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FeeInvoice", result.Id.ToString()!, existingForPerms, feeinvoice, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
