using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.SystemNotification;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.SystemNotification.Commands;
using AutoMapper;
using Entities.Models.SystemNotification;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.SystemNotification.Handlers
{
    public class CreateSystemNotificationFormCommandHandler : IRequestHandler<CreateSystemNotificationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ISystemNotification _context;
        private readonly SystemNotificationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly SystemNotificationActions _systemnotificationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateSystemNotificationFormCommandHandler(
            ISystemNotification context, SystemNotificationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,SystemNotificationActions systemnotificationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _systemnotificationActions = systemnotificationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateSystemNotificationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.systemnotification?? throw new ArgumentNullException(nameof(request.systemnotification));
            var systemnotification = _mapper.Map<SystemNotificationModel>(dto);

            await _systemnotificationActions.ExecuteAllActionsAsync(systemnotification, "SystemNotificationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(systemnotification, "SystemNotificationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(systemnotification.Noticecode) && systemnotification.Noticecode.Length > 30)
                throw new InvalidOperationException("Notice Ref No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(systemnotification.Title) && systemnotification.Title.Length > 160)
                throw new InvalidOperationException("Announcement / Alert Title length exceeded. Maximum allowed is 160 characters.");
            if (!string.IsNullOrWhiteSpace(systemnotification.Noticecategory) && systemnotification.Noticecategory.Length > 50)
                throw new InvalidOperationException("Category (Admission / Exam / FeeDue / Attendance / Emergency) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(systemnotification.Deliverychannel) && systemnotification.Deliverychannel.Length > 40)
                throw new InvalidOperationException("Channel (Portal / Email / SMS / Push) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(systemnotification.Targetaudience) && systemnotification.Targetaudience.Length > 60)
                throw new InvalidOperationException("Target Audience (All / Students / Faculty / HOD) length exceeded. Maximum allowed is 60 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(systemnotification, "SystemNotification", 15);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateSystemNotificationForm(systemnotification);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            systemnotification.ID = result.Id;

            // Save SystemNotification_TargetCampuses mapping table
            if (!string.IsNullOrWhiteSpace(systemnotification.Targetcampuses_CampusIds))
            {

                var targetcampusesMappings = systemnotification.Targetcampuses_CampusIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => new SystemNotification_TargetCampusesModel
                    {
                        SystemNotificationID = systemnotification.ID,
                        CampusID = Int32.Parse(id)
                    }).ToList();

                if (targetcampusesMappings.Any())
                    await _context.SaveSystemNotification_TargetCampusesMappings(targetcampusesMappings);
            }

            List<string> reportNames = await _systemnotificationActions.ExecuteAllActionsAsync(systemnotification, "SystemNotificationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(15, "SystemNotification", result.Id.ToString()!, systemnotification.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("SystemNotification", result.Id.ToString()!, systemnotification, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
