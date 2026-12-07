using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.StudentProfile;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.StudentProfile.Commands;
using AutoMapper;
using Entities.Models.StudentProfile;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.StudentProfile.Handlers
{
    public class CreateStudentProfileFormCommandHandler : IRequestHandler<CreateStudentProfileFormCommand, CreationResponseModel<Int32>>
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

        public CreateStudentProfileFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateStudentProfileFormCommand request, CancellationToken cancellationToken)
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

            await _studentprofileActions.ExecuteAllActionsAsync(studentprofile, "StudentProfileForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(studentprofile, "StudentProfileForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(studentprofile.Studentidcode) && studentprofile.Studentidcode.Length > 40)
                throw new InvalidOperationException("Student Roll / Reg ID (e.g. UNI2026-00125) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Fullname) && studentprofile.Fullname.Length > 150)
                throw new InvalidOperationException("Student Full Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Enrollmentstatus) && studentprofile.Enrollmentstatus.Length > 40)
                throw new InvalidOperationException("Status (Active / Promoted / Transferred / Graduated / Withdrawn) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Admissioncategory) && studentprofile.Admissioncategory.Length > 40)
                throw new InvalidOperationException("Admission Category length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Email) && studentprofile.Email.Length > 120)
                throw new InvalidOperationException("University Email length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Phonenumber) && studentprofile.Phonenumber.Length > 30)
                throw new InvalidOperationException("Mobile No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Guardianname) && studentprofile.Guardianname.Length > 120)
                throw new InvalidOperationException("Parent / Guardian Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(studentprofile.Guardianphone) && studentprofile.Guardianphone.Length > 30)
                throw new InvalidOperationException("Guardian Contact length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(studentprofile, "StudentProfile", 18);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateStudentProfileForm(studentprofile);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            studentprofile.ID = result.Id;

            List<string> reportNames = await _studentprofileActions.ExecuteAllActionsAsync(studentprofile, "StudentProfileForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(18, "StudentProfile", result.Id.ToString()!, studentprofile.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("StudentProfile", result.Id.ToString()!, studentprofile, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
