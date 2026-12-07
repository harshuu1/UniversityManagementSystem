using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.StudentAcademicHistory;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.StudentAcademicHistory;
using Application.Modules.StudentAcademicHistory.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.StudentAcademicHistory.Handlers
{
    public class UpdateStudentAcademicHistoryFormCommandHandler : IRequestHandler<UpdateStudentAcademicHistoryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IStudentAcademicHistory _context;
        private readonly StudentAcademicHistoryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StudentAcademicHistoryActions _studentacademichistoryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateStudentAcademicHistoryFormCommandHandler(
            IStudentAcademicHistory context, StudentAcademicHistoryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,StudentAcademicHistoryActions studentacademichistoryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _studentacademichistoryActions = studentacademichistoryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateStudentAcademicHistoryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.studentacademichistory?? throw new ArgumentNullException(nameof(request.studentacademichistory));
            var studentacademichistory = _mapper.Map<StudentAcademicHistoryModel>(dto);
                if (studentacademichistory.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("StudentAcademicHistory", studentacademichistory.ID.ToString()!);

            await _studentacademichistoryActions.ExecuteAllActionsAsync(studentacademichistory, "StudentAcademicHistoryForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(studentacademichistory, "StudentAcademicHistoryForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (studentacademichistory.Creditsregistered > 9999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Registered Credits.");
            if (studentacademichistory.Creditsearned > 9999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Earned Credits.");
            if (studentacademichistory.Semestersgpa > 99.99m) throw new InvalidOperationException("Please enter a valid allowed range for Semester SGPA.");
            if (studentacademichistory.Cumulativecgpa > 99.99m) throw new InvalidOperationException("Please enter a valid allowed range for Cumulative CGPA.");
            if (!string.IsNullOrWhiteSpace(studentacademichistory.Historycode) && studentacademichistory.Historycode.Length > 40) throw new InvalidOperationException("Academic Snapshot ID length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentacademichistory.Promotionstatus) && studentacademichistory.Promotionstatus.Length > 40) throw new InvalidOperationException("Outcome (Promoted / Backlog / Graduated) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetStudentAcademicHistoryById(studentacademichistory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(studentacademichistory, existingForPerms, "StudentAcademicHistory", 19);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateStudentAcademicHistoryForm(studentacademichistory);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _studentacademichistoryActions.ExecuteAllActionsAsync(studentacademichistory, "StudentAcademicHistoryForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("StudentAcademicHistory", result.Id.ToString()!, existingForPerms, studentacademichistory, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
