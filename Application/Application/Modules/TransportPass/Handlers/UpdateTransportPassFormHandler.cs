using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TransportPass;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.TransportPass;
using Application.Modules.TransportPass.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.TransportPass.Handlers
{
    public class UpdateTransportPassFormCommandHandler : IRequestHandler<UpdateTransportPassFormCommand, CreationResponseModel<Int32>>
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

        public UpdateTransportPassFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTransportPassFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.transportpass?? throw new ArgumentNullException(nameof(request.transportpass));
            var transportpass = _mapper.Map<TransportPassModel>(dto);
                if (transportpass.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("TransportPass", transportpass.ID.ToString()!);

            await _transportpassActions.ExecuteAllActionsAsync(transportpass, "TransportPassForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(transportpass, "TransportPassForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(transportpass.Passnumber) && transportpass.Passnumber.Length > 40) throw new InvalidOperationException("Bus Pass No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(transportpass.Boardingstop) && transportpass.Boardingstop.Length > 100) throw new InvalidOperationException("Boarding Stop length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(transportpass.Passstatus) && transportpass.Passstatus.Length > 30) throw new InvalidOperationException("Status (Active / Expired) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetTransportPassById(transportpass.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(transportpass, existingForPerms, "TransportPass", 42);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateTransportPassForm(transportpass);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _transportpassActions.ExecuteAllActionsAsync(transportpass, "TransportPassForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("TransportPass", result.Id.ToString()!, existingForPerms, transportpass, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
