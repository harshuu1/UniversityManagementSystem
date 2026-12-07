using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.Campus;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.Campus;
using Application.Modules.Campus.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.Campus.Handlers
{
    public class UpdateCampusFormCommandHandler : IRequestHandler<UpdateCampusFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICampus _context;
        private readonly CampusRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CampusActions _campusActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateCampusFormCommandHandler(
            ICampus context, CampusRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CampusActions campusActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _campusActions = campusActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCampusFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.campus?? throw new ArgumentNullException(nameof(request.campus));
            var campus = _mapper.Map<CampusModel>(dto);
                if (campus.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("Campus", campus.ID.ToString()!);

            await _campusActions.ExecuteAllActionsAsync(campus, "CampusForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(campus, "CampusForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(campus.Campuscode) && campus.Campuscode.Length > 30) throw new InvalidOperationException("Campus Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(campus.Campusname) && campus.Campusname.Length > 150) throw new InvalidOperationException("Campus Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(campus.Campusdirector) && campus.Campusdirector.Length > 100) throw new InvalidOperationException("Campus Director length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(campus.City) && campus.City.Length > 100) throw new InvalidOperationException("City length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(campus.State) && campus.State.Length > 100) throw new InvalidOperationException("State length exceeded. Maximum allowed is 100 characters.");

            var existingForPerms = await _context.GetCampusById(campus.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(campus, existingForPerms, "Campus", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateCampusForm(campus);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _campusActions.ExecuteAllActionsAsync(campus, "CampusForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("Campus", result.Id.ToString()!, existingForPerms, campus, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
