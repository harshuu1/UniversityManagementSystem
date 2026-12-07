using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HostelRoomAllocation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.HostelRoomAllocation.Commands;
using AutoMapper;
using Entities.Models.HostelRoomAllocation;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class CreateHostelRoomAllocationFormCommandHandler : IRequestHandler<CreateHostelRoomAllocationFormCommand, CreationResponseModel<Int32>>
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

        public CreateHostelRoomAllocationFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateHostelRoomAllocationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hostelroomallocation?? throw new ArgumentNullException(nameof(request.hostelroomallocation));
            var hostelroomallocation = _mapper.Map<HostelRoomAllocationModel>(dto);

            await _hostelroomallocationActions.ExecuteAllActionsAsync(hostelroomallocation, "HostelRoomAllocationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(hostelroomallocation, "HostelRoomAllocationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Allocationcode) && hostelroomallocation.Allocationcode.Length > 40)
                throw new InvalidOperationException("Bed Allocation Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Roomnumber) && hostelroomallocation.Roomnumber.Length > 20)
                throw new InvalidOperationException("Room No length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Bednumber) && hostelroomallocation.Bednumber.Length > 20)
                throw new InvalidOperationException("Bed Slot length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(hostelroomallocation.Allocationstatus) && hostelroomallocation.Allocationstatus.Length > 30)
                throw new InvalidOperationException("Status (Occupied / Vacated) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(hostelroomallocation, "HostelRoomAllocation", 40);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateHostelRoomAllocationForm(hostelroomallocation);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            hostelroomallocation.ID = result.Id;

            List<string> reportNames = await _hostelroomallocationActions.ExecuteAllActionsAsync(hostelroomallocation, "HostelRoomAllocationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(40, "HostelRoomAllocation", result.Id.ToString()!, hostelroomallocation.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("HostelRoomAllocation", result.Id.ToString()!, hostelroomallocation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
