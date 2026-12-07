using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HostelBuilding;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.HostelBuilding;
using Application.Modules.HostelBuilding.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.HostelBuilding.Handlers
{
    public class UpdateHostelBuildingFormCommandHandler : IRequestHandler<UpdateHostelBuildingFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHostelBuilding _context;
        private readonly HostelBuildingRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HostelBuildingActions _hostelbuildingActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateHostelBuildingFormCommandHandler(
            IHostelBuilding context, HostelBuildingRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HostelBuildingActions hostelbuildingActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _hostelbuildingActions = hostelbuildingActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHostelBuildingFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hostelbuilding?? throw new ArgumentNullException(nameof(request.hostelbuilding));
            var hostelbuilding = _mapper.Map<HostelBuildingModel>(dto);
                if (hostelbuilding.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("HostelBuilding", hostelbuilding.ID.ToString()!);

            await _hostelbuildingActions.ExecuteAllActionsAsync(hostelbuilding, "HostelBuildingForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(hostelbuilding, "HostelBuildingForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hostelbuilding.Hostelcode) && hostelbuilding.Hostelcode.Length > 30) throw new InvalidOperationException("Hostel Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(hostelbuilding.Hostelname) && hostelbuilding.Hostelname.Length > 120) throw new InvalidOperationException("Hostel / Hall Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(hostelbuilding.Hosteltype) && hostelbuilding.Hosteltype.Length > 30) throw new InvalidOperationException("Type (Boys / Girls / PG / Married) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(hostelbuilding.Wardenname) && hostelbuilding.Wardenname.Length > 120) throw new InvalidOperationException("Hostel Warden length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetHostelBuildingById(hostelbuilding.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(hostelbuilding, existingForPerms, "HostelBuilding", 39);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateHostelBuildingForm(hostelbuilding);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _hostelbuildingActions.ExecuteAllActionsAsync(hostelbuilding, "HostelBuildingForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("HostelBuilding", result.Id.ToString()!, existingForPerms, hostelbuilding, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
