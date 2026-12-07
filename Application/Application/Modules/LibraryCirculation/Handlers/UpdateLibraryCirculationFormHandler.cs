using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.LibraryCirculation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.LibraryCirculation;
using Application.Modules.LibraryCirculation.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.LibraryCirculation.Handlers
{
    public class UpdateLibraryCirculationFormCommandHandler : IRequestHandler<UpdateLibraryCirculationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ILibraryCirculation _context;
        private readonly LibraryCirculationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LibraryCirculationActions _librarycirculationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateLibraryCirculationFormCommandHandler(
            ILibraryCirculation context, LibraryCirculationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,LibraryCirculationActions librarycirculationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _librarycirculationActions = librarycirculationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateLibraryCirculationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.librarycirculation?? throw new ArgumentNullException(nameof(request.librarycirculation));
            var librarycirculation = _mapper.Map<LibraryCirculationModel>(dto);
                if (librarycirculation.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("LibraryCirculation", librarycirculation.ID.ToString()!);

            await _librarycirculationActions.ExecuteAllActionsAsync(librarycirculation, "LibraryCirculationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(librarycirculation, "LibraryCirculationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(librarycirculation.Issuerefno) && librarycirculation.Issuerefno.Length > 40) throw new InvalidOperationException("Circulation Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(librarycirculation.Circulationstatus) && librarycirculation.Circulationstatus.Length > 30) throw new InvalidOperationException("Status (Issued / Returned / Overdue) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetLibraryCirculationById(librarycirculation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(librarycirculation, existingForPerms, "LibraryCirculation", 38);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(librarycirculation, "FineAmount", "MAX(0, OverdueDays * DailyFineRate)", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateLibraryCirculationForm(librarycirculation);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _librarycirculationActions.ExecuteAllActionsAsync(librarycirculation, "LibraryCirculationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("LibraryCirculation", result.Id.ToString()!, existingForPerms, librarycirculation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
