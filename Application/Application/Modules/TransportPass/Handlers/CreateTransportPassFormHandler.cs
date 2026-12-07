using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TransportPass;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.TransportPass.Commands;
using AutoMapper;
using Entities.Models.TransportPass;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.TransportPass.Handlers
{
    public class CreateTransportPassFormCommandHandler : IRequestHandler<CreateTransportPassFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ITransportPass _context;
        private readonly TransportPassRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TransportPassActions _transportpassActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateTransportPassFormCommandHandler(
            ITransportPass context, TransportPassRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,TransportPassActions transportpassActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _transportpassActions = transportpassActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateTransportPassFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.transportpass?? throw new ArgumentNullException(nameof(request.transportpass));
            var transportpass = _mapper.Map<TransportPassModel>(dto);

            await _transportpassActions.ExecuteAllActionsAsync(transportpass, "TransportPassForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(transportpass, "TransportPassForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(transportpass.Passnumber) && transportpass.Passnumber.Length > 40)
                throw new InvalidOperationException("Bus Pass No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(transportpass.Boardingstop) && transportpass.Boardingstop.Length > 100)
                throw new InvalidOperationException("Boarding Stop length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(transportpass.Passstatus) && transportpass.Passstatus.Length > 30)
                throw new InvalidOperationException("Status (Active / Expired) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(transportpass, "TransportPass", 42);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateTransportPassForm(transportpass);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            transportpass.ID = result.Id;

            List<string> reportNames = await _transportpassActions.ExecuteAllActionsAsync(transportpass, "TransportPassForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(42, "TransportPass", result.Id.ToString()!, transportpass.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("TransportPass", result.Id.ToString()!, transportpass, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
