using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.StudentDocument;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.StudentDocument;
using Application.Modules.StudentDocument.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.StudentDocument.Handlers
{
    public class UpdateStudentDocumentFormCommandHandler : IRequestHandler<UpdateStudentDocumentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IStudentDocument _context;
        private readonly StudentDocumentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StudentDocumentActions _studentdocumentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateStudentDocumentFormCommandHandler(
            IStudentDocument context, StudentDocumentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,StudentDocumentActions studentdocumentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _studentdocumentActions = studentdocumentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateStudentDocumentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.studentdocument?? throw new ArgumentNullException(nameof(request.studentdocument));
            var studentdocument = _mapper.Map<StudentDocumentModel>(dto);
                if (studentdocument.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("StudentDocument", studentdocument.ID.ToString()!);

            await _studentdocumentActions.ExecuteAllActionsAsync(studentdocument, "StudentDocumentForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(studentdocument, "StudentDocumentForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(studentdocument.Documentref) && studentdocument.Documentref.Length > 40) throw new InvalidOperationException("Certificate Ref length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentdocument.Documenttype) && studentdocument.Documenttype.Length > 60) throw new InvalidOperationException("Document Type (10th/12th Marksheet / TC / Migration / Bonafide / Aadhaar) length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(studentdocument.Versionno) && studentdocument.Versionno.Length > 20) throw new InvalidOperationException("Version length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(studentdocument.Verificationstatus) && studentdocument.Verificationstatus.Length > 30) throw new InvalidOperationException("Status (Pending / Verified / Rejected) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetStudentDocumentById(studentdocument.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(studentdocument, existingForPerms, "StudentDocument", 20);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateStudentDocumentForm(studentdocument);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _studentdocumentActions.ExecuteAllActionsAsync(studentdocument, "StudentDocumentForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("StudentDocument", result.Id.ToString()!, existingForPerms, studentdocument, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
