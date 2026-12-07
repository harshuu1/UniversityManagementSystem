using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FeeStructure;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FeeStructure;
using Application.Modules.FeeStructure.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FeeStructure.Handlers
{
    public class UpdateFeeStructureFormCommandHandler : IRequestHandler<UpdateFeeStructureFormCommand, CreationResponseModel<Int32>>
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

        public UpdateFeeStructureFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFeeStructureFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.feestructure?? throw new ArgumentNullException(nameof(request.feestructure));
            var feestructure = _mapper.Map<FeeStructureModel>(dto);
                if (feestructure.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FeeStructure", feestructure.ID.ToString()!);

            await _feestructureActions.ExecuteAllActionsAsync(feestructure, "FeeStructureForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(feestructure, "FeeStructureForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(feestructure.Structurecode) && feestructure.Structurecode.Length > 40) throw new InvalidOperationException("Fee Structure Code length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetFeeStructureById(feestructure.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(feestructure, existingForPerms, "FeeStructure", 31);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(feestructure, "TotalSemesterFee", "TuitionFee + ExamFee + DevelopmentFee", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFeeStructureForm(feestructure);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _feestructureActions.ExecuteAllActionsAsync(feestructure, "FeeStructureForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FeeStructure", result.Id.ToString()!, existingForPerms, feestructure, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
