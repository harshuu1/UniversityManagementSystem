using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PaymentCollection;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.PaymentCollection.Commands;
using AutoMapper;
using Entities.Models.PaymentCollection;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.PaymentCollection.Handlers
{
    public class CreatePaymentCollectionFormCommandHandler : IRequestHandler<CreatePaymentCollectionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPaymentCollection _context;
        private readonly PaymentCollectionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PaymentCollectionActions _paymentcollectionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreatePaymentCollectionFormCommandHandler(
            IPaymentCollection context, PaymentCollectionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PaymentCollectionActions paymentcollectionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _paymentcollectionActions = paymentcollectionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreatePaymentCollectionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.paymentcollection?? throw new ArgumentNullException(nameof(request.paymentcollection));
            var paymentcollection = _mapper.Map<PaymentCollectionModel>(dto);

            await _paymentcollectionActions.ExecuteAllActionsAsync(paymentcollection, "PaymentCollectionForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(paymentcollection, "PaymentCollectionForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(paymentcollection.Receiptnumber) && paymentcollection.Receiptnumber.Length > 40)
                throw new InvalidOperationException("Fee Receipt No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(paymentcollection.Paymentmode) && paymentcollection.Paymentmode.Length > 40)
                throw new InvalidOperationException("Mode (Razorpay / UPI / NEFT / DD / Challan) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(paymentcollection.Gatewayref) && paymentcollection.Gatewayref.Length > 80)
                throw new InvalidOperationException("Bank / Gateway Transaction ID length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(paymentcollection.Reconciliationstatus) && paymentcollection.Reconciliationstatus.Length > 30)
                throw new InvalidOperationException("Status (Cleared / Pending / Refunded) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(paymentcollection, "PaymentCollection", 34);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreatePaymentCollectionForm(paymentcollection);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            paymentcollection.ID = result.Id;

            List<string> reportNames = await _paymentcollectionActions.ExecuteAllActionsAsync(paymentcollection, "PaymentCollectionForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(34, "PaymentCollection", result.Id.ToString()!, paymentcollection.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("PaymentCollection", result.Id.ToString()!, paymentcollection, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
