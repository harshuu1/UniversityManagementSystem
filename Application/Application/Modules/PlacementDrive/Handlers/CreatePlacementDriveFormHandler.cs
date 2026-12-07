using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PlacementDrive;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.PlacementDrive.Commands;
using AutoMapper;
using Entities.Models.PlacementDrive;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.PlacementDrive.Handlers
{
    public class CreatePlacementDriveFormCommandHandler : IRequestHandler<CreatePlacementDriveFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPlacementDrive _context;
        private readonly PlacementDriveRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PlacementDriveActions _placementdriveActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreatePlacementDriveFormCommandHandler(
            IPlacementDrive context, PlacementDriveRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PlacementDriveActions placementdriveActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _placementdriveActions = placementdriveActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreatePlacementDriveFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.placementdrive?? throw new ArgumentNullException(nameof(request.placementdrive));
            var placementdrive = _mapper.Map<PlacementDriveModel>(dto);

            await _placementdriveActions.ExecuteAllActionsAsync(placementdrive, "PlacementDriveForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(placementdrive, "PlacementDriveForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (placementdrive.Packagelpa > 9999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for CTC Package (LPA).");
            if (placementdrive.Mincgpacutoff > 99.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Eligibility CGPA Cutoff.");
            if (!string.IsNullOrWhiteSpace(placementdrive.Drivecode) && placementdrive.Drivecode.Length > 40)
                throw new InvalidOperationException("Placement Drive Code length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(placementdrive.Jobroletitle) && placementdrive.Jobroletitle.Length > 120)
                throw new InvalidOperationException("Job Role length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(placementdrive.Drivestatus) && placementdrive.Drivestatus.Length > 30)
                throw new InvalidOperationException("Status (Open / Interviewing / Closed) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(placementdrive, "PlacementDrive", 43);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreatePlacementDriveForm(placementdrive);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            placementdrive.ID = result.Id;

            // Save PlacementDrive_EligiblePrograms mapping table
            if (!string.IsNullOrWhiteSpace(placementdrive.Eligibleprograms_AcademicProgramIds))
            {

                var eligibleprogramsMappings = placementdrive.Eligibleprograms_AcademicProgramIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => new PlacementDrive_EligibleProgramsModel
                    {
                        PlacementDriveID = placementdrive.ID,
                        AcademicProgramID = Int32.Parse(id)
                    }).ToList();

                if (eligibleprogramsMappings.Any())
                    await _context.SavePlacementDrive_EligibleProgramsMappings(eligibleprogramsMappings);
            }

            List<string> reportNames = await _placementdriveActions.ExecuteAllActionsAsync(placementdrive, "PlacementDriveForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(43, "PlacementDrive", result.Id.ToString()!, placementdrive.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("PlacementDrive", result.Id.ToString()!, placementdrive, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
