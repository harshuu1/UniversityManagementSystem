using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AcademicSubject;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AcademicSubject.Commands;
using AutoMapper;
using Entities.Models.AcademicSubject;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class CreateAcademicSubjectFormCommandHandler : IRequestHandler<CreateAcademicSubjectFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAcademicSubject _context;
        private readonly AcademicSubjectRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AcademicSubjectActions _academicsubjectActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateAcademicSubjectFormCommandHandler(
            IAcademicSubject context, AcademicSubjectRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AcademicSubjectActions academicsubjectActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _academicsubjectActions = academicsubjectActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateAcademicSubjectFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.academicsubject?? throw new ArgumentNullException(nameof(request.academicsubject));
            var academicsubject = _mapper.Map<AcademicSubjectModel>(dto);

            await _academicsubjectActions.ExecuteAllActionsAsync(academicsubject, "AcademicSubjectForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(academicsubject, "AcademicSubjectForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (academicsubject.Credits > 999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Credits.");
            if (academicsubject.Maxinternalmarks > 9999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Max Internal Marks.");
            if (academicsubject.Maxexternalmarks > 9999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Max External Marks.");
            if (academicsubject.Passingmarks > 9999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Minimum Passing Marks.");
            if (!string.IsNullOrWhiteSpace(academicsubject.Coursecode) && academicsubject.Coursecode.Length > 30)
                throw new InvalidOperationException("Course / Subject Code (e.g. CSE101) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(academicsubject.Subjectname) && academicsubject.Subjectname.Length > 150)
                throw new InvalidOperationException("Subject Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(academicsubject.Subjecttype) && academicsubject.Subjecttype.Length > 40)
                throw new InvalidOperationException("Type (Theory / Practical / Lab / Project) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(academicsubject, "AcademicSubject", 8);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAcademicSubjectForm(academicsubject);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            academicsubject.ID = result.Id;

            List<string> reportNames = await _academicsubjectActions.ExecuteAllActionsAsync(academicsubject, "AcademicSubjectForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(8, "AcademicSubject", result.Id.ToString()!, academicsubject.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AcademicSubject", result.Id.ToString()!, academicsubject, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
