using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.GrievanceTicket;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.GrievanceTicket.Commands;
using AutoMapper;
using Entities.Models.GrievanceTicket;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class CreateGrievanceTicketFormCommandHandler : IRequestHandler<CreateGrievanceTicketFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IGrievanceTicket _context;
        private readonly GrievanceTicketRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GrievanceTicketActions _grievanceticketActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateGrievanceTicketFormCommandHandler(
            IGrievanceTicket context, GrievanceTicketRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,GrievanceTicketActions grievanceticketActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _grievanceticketActions = grievanceticketActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateGrievanceTicketFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.grievanceticket?? throw new ArgumentNullException(nameof(request.grievanceticket));
            var grievanceticket = _mapper.Map<GrievanceTicketModel>(dto);

            await _grievanceticketActions.ExecuteAllActionsAsync(grievanceticket, "GrievanceTicketForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(grievanceticket, "GrievanceTicketForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(grievanceticket.Ticketnumber) && grievanceticket.Ticketnumber.Length > 40)
                throw new InvalidOperationException("Grievance Ticket No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(grievanceticket.Category) && grievanceticket.Category.Length > 50)
                throw new InvalidOperationException("Category (Academic / Exam / AntiRagging / Hostel / Fee) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(grievanceticket.Priority) && grievanceticket.Priority.Length > 30)
                throw new InvalidOperationException("Priority (Low / High / Urgent) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(grievanceticket.Ticketstatus) && grievanceticket.Ticketstatus.Length > 30)
                throw new InvalidOperationException("Status (Open / CommitteeReview / Resolved) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(grievanceticket, "GrievanceTicket", 53);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateGrievanceTicketForm(grievanceticket);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            grievanceticket.ID = result.Id;

            List<string> reportNames = await _grievanceticketActions.ExecuteAllActionsAsync(grievanceticket, "GrievanceTicketForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(53, "GrievanceTicket", result.Id.ToString()!, grievanceticket.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("GrievanceTicket", result.Id.ToString()!, grievanceticket, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
