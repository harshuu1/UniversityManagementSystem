using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AcademicSession;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AcademicSession.Commands;
using AutoMapper;
using Entities.Models.AcademicSession;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AcademicSession.Handlers
{
    public class CreateAcademicSessionFormCommandHandler : IRequestHandler<CreateAcademicSessionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAcademicSession _context;
        private readonly AcademicSessionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AcademicSessionActions _academicsessionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateAcademicSessionFormCommandHandler(
            IAcademicSession context, AcademicSessionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AcademicSessionActions academicsessionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _academicsessionActions = academicsessionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicSessionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.academicsession?? throw new ArgumentNullException(nameof(request.academicsession));
            var academicsession = _mapper.Map<AcademicSessionModel>(dto);

            await _academicsessionActions.ExecuteAllActionsAsync(academicsession, "AcademicSessionForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(academicsession, "AcademicSessionForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(academicsession.Sessioncode) && academicsession.Sessioncode.Length > 30)
                throw new InvalidOperationException("Session Code (e.g. AY2026-27) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(academicsession.Sessionname) && academicsession.Sessionname.Length > 100)
                throw new InvalidOperationException("Academic Session Name length exceeded. Maximum allowed is 100 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(academicsession, "AcademicSession", 6);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAcademicSessionForm(academicsession);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            academicsession.ID = result.Id;

            List<string> reportNames = await _academicsessionActions.ExecuteAllActionsAsync(academicsession, "AcademicSessionForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(6, "AcademicSession", result.Id.ToString()!, academicsession.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AcademicSession", result.Id.ToString()!, academicsession, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
