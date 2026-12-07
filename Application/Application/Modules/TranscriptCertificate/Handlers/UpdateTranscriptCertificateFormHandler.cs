using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TranscriptCertificate;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.TranscriptCertificate;
using Application.Modules.TranscriptCertificate.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class UpdateTranscriptCertificateFormCommandHandler : IRequestHandler<UpdateTranscriptCertificateFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ITranscriptCertificate _context;
        private readonly TranscriptCertificateRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TranscriptCertificateActions _transcriptcertificateActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateTranscriptCertificateFormCommandHandler(
            ITranscriptCertificate context, TranscriptCertificateRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,TranscriptCertificateActions transcriptcertificateActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _transcriptcertificateActions = transcriptcertificateActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTranscriptCertificateFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.transcriptcertificate?? throw new ArgumentNullException(nameof(request.transcriptcertificate));
            var transcriptcertificate = _mapper.Map<TranscriptCertificateModel>(dto);

            if (!string.IsNullOrEmpty(transcriptcertificate.RegistrarSignatureBase64))
            {
                if (transcriptcertificate.RegistrarSignatureBase64.StartsWith("data:image"))
                {
                    var base64 = transcriptcertificate.RegistrarSignatureBase64.Split(',')[1];
                    transcriptcertificate.RegistrarSignature = Convert.FromBase64String(base64);
                }
            }
                if (transcriptcertificate.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("TranscriptCertificate", transcriptcertificate.ID.ToString()!);

            await _transcriptcertificateActions.ExecuteAllActionsAsync(transcriptcertificate, "TranscriptCertificateForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(transcriptcertificate, "TranscriptCertificateForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (transcriptcertificate.Finalcgpa > 99.99m) throw new InvalidOperationException("Please enter a valid allowed range for Final CGPA.");
            if (!string.IsNullOrWhiteSpace(transcriptcertificate.Certificateno) && transcriptcertificate.Certificateno.Length > 40) throw new InvalidOperationException("Certificate / Transcript No length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(transcriptcertificate.Certificatetype) && transcriptcertificate.Certificatetype.Length > 50) throw new InvalidOperationException("Type (Transcript / Provisional / Degree / ConsolidatedMarksheet) length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(transcriptcertificate.Verificationstatus) && transcriptcertificate.Verificationstatus.Length > 30) throw new InvalidOperationException("Status (Issued / Verified / Revoked) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetTranscriptCertificateById(transcriptcertificate.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(transcriptcertificate, existingForPerms, "TranscriptCertificate", 30);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateTranscriptCertificateForm(transcriptcertificate);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _transcriptcertificateActions.ExecuteAllActionsAsync(transcriptcertificate, "TranscriptCertificateForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("TranscriptCertificate", result.Id.ToString()!, existingForPerms, transcriptcertificate, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
