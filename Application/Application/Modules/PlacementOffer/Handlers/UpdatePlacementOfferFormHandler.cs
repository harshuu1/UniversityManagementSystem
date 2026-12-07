using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PlacementOffer;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.PlacementOffer;
using Application.Modules.PlacementOffer.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.PlacementOffer.Handlers
{
    public class UpdatePlacementOfferFormCommandHandler : IRequestHandler<UpdatePlacementOfferFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPlacementOffer _context;
        private readonly PlacementOfferRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PlacementOfferActions _placementofferActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdatePlacementOfferFormCommandHandler(
            IPlacementOffer context, PlacementOfferRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PlacementOfferActions placementofferActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _placementofferActions = placementofferActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePlacementOfferFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.placementoffer?? throw new ArgumentNullException(nameof(request.placementoffer));
            var placementoffer = _mapper.Map<PlacementOfferModel>(dto);
                if (placementoffer.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("PlacementOffer", placementoffer.ID.ToString()!);

            await _placementofferActions.ExecuteAllActionsAsync(placementoffer, "PlacementOfferForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(placementoffer, "PlacementOfferForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (placementoffer.Offeredctclpa > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Offered CTC (LPA).");
            if (!string.IsNullOrWhiteSpace(placementoffer.Offercode) && placementoffer.Offercode.Length > 40) throw new InvalidOperationException("Offer Letter Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(placementoffer.Offerstatus) && placementoffer.Offerstatus.Length > 30) throw new InvalidOperationException("Status (Issued / Accepted / Joined / Declined) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetPlacementOfferById(placementoffer.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(placementoffer, existingForPerms, "PlacementOffer", 44);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdatePlacementOfferForm(placementoffer);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _placementofferActions.ExecuteAllActionsAsync(placementoffer, "PlacementOfferForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("PlacementOffer", result.Id.ToString()!, existingForPerms, placementoffer, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
