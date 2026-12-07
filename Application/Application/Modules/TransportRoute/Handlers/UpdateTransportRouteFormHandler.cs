using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TransportRoute;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.TransportRoute;
using Application.Modules.TransportRoute.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.TransportRoute.Handlers
{
    public class UpdateTransportRouteFormCommandHandler : IRequestHandler<UpdateTransportRouteFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ITransportRoute _context;
        private readonly TransportRouteRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TransportRouteActions _transportrouteActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateTransportRouteFormCommandHandler(
            ITransportRoute context, TransportRouteRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,TransportRouteActions transportrouteActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _transportrouteActions = transportrouteActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTransportRouteFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.transportroute?? throw new ArgumentNullException(nameof(request.transportroute));
            var transportroute = _mapper.Map<TransportRouteModel>(dto);
                if (transportroute.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("TransportRoute", transportroute.ID.ToString()!);

            await _transportrouteActions.ExecuteAllActionsAsync(transportroute, "TransportRouteForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(transportroute, "TransportRouteForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(transportroute.Routecode) && transportroute.Routecode.Length > 30) throw new InvalidOperationException("Route Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(transportroute.Routename) && transportroute.Routename.Length > 140) throw new InvalidOperationException("Bus Route Name length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(transportroute.Vehicleregno) && transportroute.Vehicleregno.Length > 30) throw new InvalidOperationException("Bus Registration No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(transportroute.Drivername) && transportroute.Drivername.Length > 100) throw new InvalidOperationException("Driver Name length exceeded. Maximum allowed is 100 characters.");

            var existingForPerms = await _context.GetTransportRouteById(transportroute.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(transportroute, existingForPerms, "TransportRoute", 41);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateTransportRouteForm(transportroute);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _transportrouteActions.ExecuteAllActionsAsync(transportroute, "TransportRouteForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("TransportRoute", result.Id.ToString()!, existingForPerms, transportroute, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
