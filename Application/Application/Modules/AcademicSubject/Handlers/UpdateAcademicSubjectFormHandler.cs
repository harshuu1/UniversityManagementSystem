using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AcademicSubject;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.AcademicSubject;
using Application.Modules.AcademicSubject.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.AcademicSubject.Handlers
{
    public class UpdateAcademicSubjectFormCommandHandler : IRequestHandler<UpdateAcademicSubjectFormCommand, CreationResponseModel<Int32>>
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

        public UpdateAcademicSubjectFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAcademicSubjectFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.academicsubject?? throw new ArgumentNullException(nameof(request.academicsubject));
            var academicsubject = _mapper.Map<AcademicSubjectModel>(dto);
                if (academicsubject.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("AcademicSubject", academicsubject.ID.ToString()!);

            await _academicsubjectActions.ExecuteAllActionsAsync(academicsubject, "AcademicSubjectForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(academicsubject, "AcademicSubjectForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (academicsubject.Credits > 999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Credits.");
            if (academicsubject.Maxinternalmarks > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Max Internal Marks.");
            if (academicsubject.Maxexternalmarks > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Max External Marks.");
            if (academicsubject.Passingmarks > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Minimum Passing Marks.");
            if (!string.IsNullOrWhiteSpace(academicsubject.Coursecode) && academicsubject.Coursecode.Length > 30) throw new InvalidOperationException("Course / Subject Code (e.g. CSE101) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(academicsubject.Subjectname) && academicsubject.Subjectname.Length > 150) throw new InvalidOperationException("Subject Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(academicsubject.Subjecttype) && academicsubject.Subjecttype.Length > 40) throw new InvalidOperationException("Type (Theory / Practical / Lab / Project) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetAcademicSubjectById(academicsubject.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(academicsubject, existingForPerms, "AcademicSubject", 8);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateAcademicSubjectForm(academicsubject);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _academicsubjectActions.ExecuteAllActionsAsync(academicsubject, "AcademicSubjectForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("AcademicSubject", result.Id.ToString()!, existingForPerms, academicsubject, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
