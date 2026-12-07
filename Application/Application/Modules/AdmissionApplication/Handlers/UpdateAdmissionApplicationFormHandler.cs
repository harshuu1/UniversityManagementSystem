using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AdmissionApplication;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.AdmissionApplication;
using Application.Modules.AdmissionApplication.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.AdmissionApplication.Handlers
{
    public class UpdateAdmissionApplicationFormCommandHandler : IRequestHandler<UpdateAdmissionApplicationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAdmissionApplication _context;
        private readonly AdmissionApplicationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AdmissionApplicationActions _admissionapplicationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateAdmissionApplicationFormCommandHandler(
            IAdmissionApplication context, AdmissionApplicationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AdmissionApplicationActions admissionapplicationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _admissionapplicationActions = admissionapplicationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAdmissionApplicationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.admissionapplication?? throw new ArgumentNullException(nameof(request.admissionapplication));
            var admissionapplication = _mapper.Map<AdmissionApplicationModel>(dto);

            if (!string.IsNullOrEmpty(admissionapplication.ApplicantSignatureBase64))
            {
                if (admissionapplication.ApplicantSignatureBase64.StartsWith("data:image"))
                {
                    var base64 = admissionapplication.ApplicantSignatureBase64.Split(',')[1];
                    admissionapplication.ApplicantSignature = Convert.FromBase64String(base64);
                }
            }
                if (admissionapplication.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("AdmissionApplication", admissionapplication.ID.ToString()!);

            await _admissionapplicationActions.ExecuteAllActionsAsync(admissionapplication, "AdmissionApplicationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(admissionapplication, "AdmissionApplicationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (admissionapplication.Qualifyingpercent > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for 12th / Qualifying Exam (%).");
            if (admissionapplication.Entrancescore > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Entrance Test Score.");
            if (admissionapplication.Compositemeritscore > 999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Composite Merit Score (Auto Formula).");
            if (!string.IsNullOrWhiteSpace(admissionapplication.Applicationnumber) && admissionapplication.Applicationnumber.Length > 40) throw new InvalidOperationException("Application No (UNI-ADM-2026) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(admissionapplication.Applicantname) && admissionapplication.Applicantname.Length > 140) throw new InvalidOperationException("Applicant Full Name length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(admissionapplication.Applicantemail) && admissionapplication.Applicantemail.Length > 120) throw new InvalidOperationException("Email length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(admissionapplication.Phonenumber) && admissionapplication.Phonenumber.Length > 30) throw new InvalidOperationException("Phone length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(admissionapplication.Admissioncategory) && admissionapplication.Admissioncategory.Length > 40) throw new InvalidOperationException("Category (General / OBC / SC / ST / EWS / Management) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(admissionapplication.Workflowstatus) && admissionapplication.Workflowstatus.Length > 40) throw new InvalidOperationException("Stage (Submitted / DocVerified / MeritListed / Enrolled / Rejected) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetAdmissionApplicationById(admissionapplication.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(admissionapplication, existingForPerms, "AdmissionApplication", 17);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(admissionapplication, "CompositeMeritScore", "ROUND(EntranceScore + QualifyingPercent * 0.25, 2)", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateAdmissionApplicationForm(admissionapplication);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _admissionapplicationActions.ExecuteAllActionsAsync(admissionapplication, "AdmissionApplicationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("AdmissionApplication", result.Id.ToString()!, existingForPerms, admissionapplication, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
