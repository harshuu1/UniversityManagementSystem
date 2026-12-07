using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FeeStructure;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.FeeStructure.Commands;
using AutoMapper;
using Entities.Models.FeeStructure;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.FeeStructure.Handlers
{
    public class CreateFeeStructureFormCommandHandler : IRequestHandler<CreateFeeStructureFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFeeStructure _context;
        private readonly FeeStructureRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FeeStructureActions _feestructureActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateFeeStructureFormCommandHandler(
            IFeeStructure context, FeeStructureRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FeeStructureActions feestructureActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _feestructureActions = feestructureActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateFeeStructureFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.feestructure?? throw new ArgumentNullException(nameof(request.feestructure));
            var feestructure = _mapper.Map<FeeStructureModel>(dto);

            await _feestructureActions.ExecuteAllActionsAsync(feestructure, "FeeStructureForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(feestructure, "FeeStructureForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(feestructure.Structurecode) && feestructure.Structurecode.Length > 40)
                throw new InvalidOperationException("Fee Structure Code length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(feestructure, "FeeStructure", 31);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(feestructure, "TotalSemesterFee", "TuitionFee + ExamFee + DevelopmentFee", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateFeeStructureForm(feestructure);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            feestructure.ID = result.Id;

            List<string> reportNames = await _feestructureActions.ExecuteAllActionsAsync(feestructure, "FeeStructureForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(31, "FeeStructure", result.Id.ToString()!, feestructure.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("FeeStructure", result.Id.ToString()!, feestructure, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
