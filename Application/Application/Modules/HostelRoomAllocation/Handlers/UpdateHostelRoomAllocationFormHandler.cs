using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HostelRoomAllocation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.HostelRoomAllocation;
using Application.Modules.HostelRoomAllocation.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class UpdateHostelRoomAllocationFormCommandHandler : IRequestHandler<UpdateHostelRoomAllocationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHostelRoomAllocation _context;
        private readonly HostelRoomAllocationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HostelRoomAllocationActions _hostelroomallocationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateHostelRoomAllocationFormCommandHandler(
            IHostelRoomAllocation context, HostelRoomAllocationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HostelRoomAllocationActions hostelroomallocationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _hostelroomallocationActions = hostelroomallocationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHostelRoomAllocationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hostelroomallocation?? throw new ArgumentNullException(nameof(request.hostelroomallocation));
            var hostelroomallocation = _mapper.Map<HostelRoomAllocationModel>(dto);
                if (hostelroomallocation.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("HostelRoomAllocation", hostelroomallocation.ID.ToString()!);

            await _hostelroomallocationActions.ExecuteAllActionsAsync(hostelroomallocation, "HostelRoomAllocationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(hostelroomallocation, "HostelRoomAllocationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Allocationcode) && hostelroomallocation.Allocationcode.Length > 40) throw new InvalidOperationException("Bed Allocation Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Roomnumber) && hostelroomallocation.Roomnumber.Length > 20) throw new InvalidOperationException("Room No length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Bednumber) && hostelroomallocation.Bednumber.Length > 20) throw new InvalidOperationException("Bed Slot length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Allocationstatus) && hostelroomallocation.Allocationstatus.Length > 30) throw new InvalidOperationException("Status (Occupied / Vacated) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetHostelRoomAllocationById(hostelroomallocation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(hostelroomallocation, existingForPerms, "HostelRoomAllocation", 40);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateHostelRoomAllocationForm(hostelroomallocation);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _hostelroomallocationActions.ExecuteAllActionsAsync(hostelroomallocation, "HostelRoomAllocationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("HostelRoomAllocation", result.Id.ToString()!, existingForPerms, hostelroomallocation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
