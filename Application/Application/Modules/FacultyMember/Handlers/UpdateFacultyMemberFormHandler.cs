using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FacultyMember;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FacultyMember;
using Application.Modules.FacultyMember.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FacultyMember.Handlers
{
    public class UpdateFacultyMemberFormCommandHandler : IRequestHandler<UpdateFacultyMemberFormCommand, CreationResponseModel<Int32>>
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

        public UpdateFacultyMemberFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFacultyMemberFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.facultymember?? throw new ArgumentNullException(nameof(request.facultymember));
            var facultymember = _mapper.Map<FacultyMemberModel>(dto);
                if (facultymember.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FacultyMember", facultymember.ID.ToString()!);

            await _facultymemberActions.ExecuteAllActionsAsync(facultymember, "FacultyMemberForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(facultymember, "FacultyMemberForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (facultymember.Weeklyteachinghours > 9999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Weekly Teaching Load (Hrs).");
            if (!string.IsNullOrWhiteSpace(facultymember.Facultycode) && facultymember.Facultycode.Length > 30) throw new InvalidOperationException("Faculty ID length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(facultymember.Fullname) && facultymember.Fullname.Length > 140) throw new InvalidOperationException("Professor / Faculty Name length exceeded. Maximum allowed is 140 characters.");
            if (!string.IsNullOrWhiteSpace(facultymember.Highestqualification) && facultymember.Highestqualification.Length > 80) throw new InvalidOperationException("Qualification (Ph.D / M.Tech / MD) length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(facultymember.Email) && facultymember.Email.Length > 120) throw new InvalidOperationException("Institutional Email length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetFacultyMemberById(facultymember.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(facultymember, existingForPerms, "FacultyMember", 23);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFacultyMemberForm(facultymember);
            // Update FacultyMember_AssignedSubjects mapping table
            if (!string.IsNullOrWhiteSpace(facultymember.Assignedsubjects_AcademicSubjectIds))
            {
                await _context.DeleteFacultyMember_AssignedSubjectsMappingsByFacultyMemberId(facultymember.ID);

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

                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _facultymemberActions.ExecuteAllActionsAsync(facultymember, "FacultyMemberForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FacultyMember", result.Id.ToString()!, existingForPerms, facultymember, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
