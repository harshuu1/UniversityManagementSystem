using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.StudentProfile;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.StudentProfile;
using Application.Modules.StudentProfile.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.StudentProfile.Handlers
{
    public class UpdateStudentProfileFormCommandHandler : IRequestHandler<UpdateStudentProfileFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IStudentProfile _context;
        private readonly StudentProfileRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StudentProfileActions _studentprofileActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateStudentProfileFormCommandHandler(
            IStudentProfile context, StudentProfileRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,StudentProfileActions studentprofileActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _studentprofileActions = studentprofileActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateStudentProfileFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.studentprofile?? throw new ArgumentNullException(nameof(request.studentprofile));
            var studentprofile = _mapper.Map<StudentProfileModel>(dto);

            if (!string.IsNullOrEmpty(studentprofile.StudentphotoImageBase64))
            {
                try
                {
                    var base64Data = studentprofile.StudentphotoImageBase64.Contains(",")
                        ? studentprofile.StudentphotoImageBase64.Split(',')[1]
                        : studentprofile.StudentphotoImageBase64;

                    studentprofile.Studentphoto = Convert.FromBase64String(base64Data);
                }
                catch (Exception ex)
                {
                    return new CreationResponseModel<Int32>
                    {
                        Id = (Int32)0,
                        Message = "Image processing failed: " + ex.Message
                    };
                }
            }
                if (studentprofile.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("StudentProfile", studentprofile.ID.ToString()!);

            await _studentprofileActions.ExecuteAllActionsAsync(studentprofile, "StudentProfileForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(studentprofile, "StudentProfileForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(studentprofile.Studentidcode) && studentprofile.Studentidcode.Length > 40) throw new InvalidOperationException("Student Roll / Reg ID (e.g. UNI2026-00125) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Fullname) && studentprofile.Fullname.Length > 150) throw new InvalidOperationException("Student Full Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Enrollmentstatus) && studentprofile.Enrollmentstatus.Length > 40) throw new InvalidOperationException("Status (Active / Promoted / Transferred / Graduated / Withdrawn) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Admissioncategory) && studentprofile.Admissioncategory.Length > 40) throw new InvalidOperationException("Admission Category length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Email) && studentprofile.Email.Length > 120) throw new InvalidOperationException("University Email length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Phonenumber) && studentprofile.Phonenumber.Length > 30) throw new InvalidOperationException("Mobile No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Guardianname) && studentprofile.Guardianname.Length > 120) throw new InvalidOperationException("Parent / Guardian Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Guardianphone) && studentprofile.Guardianphone.Length > 30) throw new InvalidOperationException("Guardian Contact length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetStudentProfileById(studentprofile.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(studentprofile, existingForPerms, "StudentProfile", 18);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateStudentProfileForm(studentprofile);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _studentprofileActions.ExecuteAllActionsAsync(studentprofile, "StudentProfileForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("StudentProfile", result.Id.ToString()!, existingForPerms, studentprofile, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
