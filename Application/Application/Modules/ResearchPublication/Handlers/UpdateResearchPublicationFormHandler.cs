using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ResearchPublication;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ResearchPublication;
using Application.Modules.ResearchPublication.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ResearchPublication.Handlers
{
    public class UpdateResearchPublicationFormCommandHandler : IRequestHandler<UpdateResearchPublicationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IResearchPublication _context;
        private readonly ResearchPublicationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ResearchPublicationActions _researchpublicationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateResearchPublicationFormCommandHandler(
            IResearchPublication context, ResearchPublicationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ResearchPublicationActions researchpublicationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _researchpublicationActions = researchpublicationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateResearchPublicationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.researchpublication?? throw new ArgumentNullException(nameof(request.researchpublication));
            var researchpublication = _mapper.Map<ResearchPublicationModel>(dto);
                if (researchpublication.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ResearchPublication", researchpublication.ID.ToString()!);

            await _researchpublicationActions.ExecuteAllActionsAsync(researchpublication, "ResearchPublicationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(researchpublication, "ResearchPublicationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (researchpublication.Impactfactor > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Impact Factor.");
            if (!string.IsNullOrWhiteSpace(researchpublication.Publicationcode) && researchpublication.Publicationcode.Length > 40) throw new InvalidOperationException("Publication ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(researchpublication.Papertitle) && researchpublication.Papertitle.Length > 180) throw new InvalidOperationException("Journal / Patent Title length exceeded. Maximum allowed is 180 characters.");
            if (!string.IsNullOrWhiteSpace(researchpublication.Publicationtype) && researchpublication.Publicationtype.Length > 40) throw new InvalidOperationException("Type (SCI Journal / Scopus / IEEE Conference / Patent) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetResearchPublicationById(researchpublication.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(researchpublication, existingForPerms, "ResearchPublication", 48);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateResearchPublicationForm(researchpublication);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _researchpublicationActions.ExecuteAllActionsAsync(researchpublication, "ResearchPublicationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ResearchPublication", result.Id.ToString()!, existingForPerms, researchpublication, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
