using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.GrievanceTicket;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.GrievanceTicket;
using Application.Modules.GrievanceTicket.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.GrievanceTicket.Handlers
{
    public class UpdateGrievanceTicketFormCommandHandler : IRequestHandler<UpdateGrievanceTicketFormCommand, CreationResponseModel<Int32>>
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

        public UpdateGrievanceTicketFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateGrievanceTicketFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.grievanceticket?? throw new ArgumentNullException(nameof(request.grievanceticket));
            var grievanceticket = _mapper.Map<GrievanceTicketModel>(dto);
                if (grievanceticket.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("GrievanceTicket", grievanceticket.ID.ToString()!);

            await _grievanceticketActions.ExecuteAllActionsAsync(grievanceticket, "GrievanceTicketForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(grievanceticket, "GrievanceTicketForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(grievanceticket.Ticketnumber) && grievanceticket.Ticketnumber.Length > 40) throw new InvalidOperationException("Grievance Ticket No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(grievanceticket.Category) && grievanceticket.Category.Length > 50) throw new InvalidOperationException("Category (Academic / Exam / AntiRagging / Hostel / Fee) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(grievanceticket.Priority) && grievanceticket.Priority.Length > 30) throw new InvalidOperationException("Priority (Low / High / Urgent) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(grievanceticket.Ticketstatus) && grievanceticket.Ticketstatus.Length > 30) throw new InvalidOperationException("Status (Open / CommitteeReview / Resolved) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetGrievanceTicketById(grievanceticket.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(grievanceticket, existingForPerms, "GrievanceTicket", 53);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateGrievanceTicketForm(grievanceticket);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _grievanceticketActions.ExecuteAllActionsAsync(grievanceticket, "GrievanceTicketForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("GrievanceTicket", result.Id.ToString()!, existingForPerms, grievanceticket, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
