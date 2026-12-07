using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FacultyMember;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.FacultyMember.Commands;
using AutoMapper;
using Entities.Models.FacultyMember;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.FacultyMember.Handlers
{
    public class CreateFacultyMemberFormCommandHandler : IRequestHandler<CreateFacultyMemberFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFacultyMember _context;
        private readonly FacultyMemberRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FacultyMemberActions _facultymemberActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateFacultyMemberFormCommandHandler(
            IFacultyMember context, FacultyMemberRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FacultyMemberActions facultymemberActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _facultymemberActions = facultymemberActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateFacultyMemberFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.facultymember?? throw new ArgumentNullException(nameof(request.facultymember));
            var facultymember = _mapper.Map<FacultyMemberModel>(dto);

            await _facultymemberActions.ExecuteAllActionsAsync(facultymember, "FacultyMemberForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(facultymember, "FacultyMemberForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (facultymember.Weeklyteachinghours > 9999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Weekly Teaching Load (Hrs).");
            if (!string.IsNullOrWhiteSpace(facultymember.Facultycode) && facultymember.Facultycode.Length > 30)
                throw new InvalidOperationException("Faculty ID length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(facultymember.Fullname) && facultymember.Fullname.Length > 140)
                throw new InvalidOperationException("Professor / Faculty Name length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(facultymember.Highestqualification) && facultymember.Highestqualification.Length > 80)
                throw new InvalidOperationException("Qualification (Ph.D / M.Tech / MD) length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(facultymember.Email) && facultymember.Email.Length > 120)
                throw new InvalidOperationException("Institutional Email length exceeded. Maximum allowed is 120 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(facultymember, "FacultyMember", 23);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateFacultyMemberForm(facultymember);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            facultymember.ID = result.Id;

            // Save FacultyMember_AssignedSubjects mapping table
            if (!string.IsNullOrWhiteSpace(facultymember.Assignedsubjects_AcademicSubjectIds))
            {

                var assignedsubjectsMappings = facultymember.Assignedsubjects_AcademicSubjectIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => new FacultyMember_AssignedSubjectsModel
                    {
                        FacultyMemberID = facultymember.ID,
                        AcademicSubjectID = Int32.Parse(id)
                    }).ToList();

                if (assignedsubjectsMappings.Any())
                    await _context.SaveFacultyMember_AssignedSubjectsMappings(assignedsubjectsMappings);
            }

            List<string> reportNames = await _facultymemberActions.ExecuteAllActionsAsync(facultymember, "FacultyMemberForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(23, "FacultyMember", result.Id.ToString()!, facultymember.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("FacultyMember", result.Id.ToString()!, facultymember, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
