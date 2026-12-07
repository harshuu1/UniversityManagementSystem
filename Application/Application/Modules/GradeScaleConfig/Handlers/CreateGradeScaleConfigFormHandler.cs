using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.GradeScaleConfig;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.GradeScaleConfig.Commands;
using AutoMapper;
using Entities.Models.GradeScaleConfig;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.GradeScaleConfig.Handlers
{
    public class CreateGradeScaleConfigFormCommandHandler : IRequestHandler<CreateGradeScaleConfigFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IGradeScaleConfig _context;
        private readonly GradeScaleConfigRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GradeScaleConfigActions _gradescaleconfigActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateGradeScaleConfigFormCommandHandler(
            IGradeScaleConfig context, GradeScaleConfigRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,GradeScaleConfigActions gradescaleconfigActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _gradescaleconfigActions = gradescaleconfigActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateGradeScaleConfigFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.gradescaleconfig?? throw new ArgumentNullException(nameof(request.gradescaleconfig));
            var gradescaleconfig = _mapper.Map<GradeScaleConfigModel>(dto);

            await _gradescaleconfigActions.ExecuteAllActionsAsync(gradescaleconfig, "GradeScaleConfigForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(gradescaleconfig, "GradeScaleConfigForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (gradescaleconfig.Minpercentage > 999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Min Percentage (%).");
            if (gradescaleconfig.Maxpercentage > 999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Max Percentage (%).");
            if (gradescaleconfig.Gradepoints > 99.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Grade Point (0-10 Scale).");
            if (!string.IsNullOrWhiteSpace(gradescaleconfig.Regulationcode) && gradescaleconfig.Regulationcode.Length > 40)
                throw new InvalidOperationException("Academic Regulation Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(gradescaleconfig.Gradeletter) && gradescaleconfig.Gradeletter.Length > 10)
                throw new InvalidOperationException("Letter Grade (O / A+ / A / B+ / F) length exceeded. Maximum allowed is 10 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(gradescaleconfig, "GradeScaleConfig", 9);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateGradeScaleConfigForm(gradescaleconfig);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            gradescaleconfig.ID = result.Id;

            List<string> reportNames = await _gradescaleconfigActions.ExecuteAllActionsAsync(gradescaleconfig, "GradeScaleConfigForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(9, "GradeScaleConfig", result.Id.ToString()!, gradescaleconfig.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("GradeScaleConfig", result.Id.ToString()!, gradescaleconfig, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
